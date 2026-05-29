using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.TeamMembers;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.TeamMembers;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class TeamMemberService : ITeamMemberService
    {
        private readonly ApplicationDbContext _context;

        public TeamMemberService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<TeamMemberResponse>> GetTeamMembersForAdminAsync(TeamMemberFilter filter)
        {
            var query = _context.TeamMembers.IgnoreQueryFilters().AsNoTracking();

            if (filter.IsDeleted) query = query.Where(t => t.DeletedAt != null);
            else query = query.Where(t => t.DeletedAt == null);

            if (filter.IsActive.HasValue) query = query.Where(t => t.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim();
                query = query.Where(t => t.FullName.Contains(kw) || t.Position.Contains(kw));
            }

            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderBy(t => t.DisplayOrder)
                .ThenByDescending(t => t.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(t => new TeamMemberResponse
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Position = t.Position,
                    AvatarUrl = t.AvatarUrl,
                    Bio = t.Bio,
                    DisplayOrder = t.DisplayOrder,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt
                }).ToListAsync();

            return new PagedResponse<TeamMemberResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<TeamMemberResponse> GetTeamMemberByIdAsync(int id)
        {
            var member = await _context.TeamMembers.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == id);
            if (member == null) throw new NotFoundException("Thành viên không tồn tại.");

            return new TeamMemberResponse
            {
                Id = member.Id,
                FullName = member.FullName,
                Position = member.Position,
                AvatarUrl = member.AvatarUrl,
                Bio = member.Bio,
                DisplayOrder = member.DisplayOrder,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt
            };
        }

        public async Task<TeamMemberResponse> CreateTeamMemberAsync(TeamMemberRequest request)
        {
            var member = new TeamMember
            {
                FullName = request.FullName,
                Position = request.Position,
                Bio = request.Bio,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            if (request.AvatarFile != null)
                member.AvatarUrl = await FileHelper.UploadFileAsync(request.AvatarFile, "teams");

            _context.TeamMembers.Add(member);
            await _context.SaveChangesAsync();

            return await GetTeamMemberByIdAsync(member.Id);
        }

        public async Task<bool> UpdateTeamMemberAsync(int id, TeamMemberRequest request)
        {
            var member = await _context.TeamMembers.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);
            if (member == null) throw new NotFoundException("Thành viên không tồn tại hoặc đã bị xóa.");

            member.FullName = request.FullName;
            member.Position = request.Position;
            member.Bio = request.Bio;
            member.DisplayOrder = request.DisplayOrder;
            member.IsActive = request.IsActive;
            member.UpdatedAt = DateTime.UtcNow;

            if (request.AvatarFile != null)
            {
                var newAvatar = await FileHelper.UploadFileAsync(request.AvatarFile, "teams");
                if (!string.IsNullOrEmpty(newAvatar)) member.AvatarUrl = newAvatar;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTeamMemberAsync(int id)
        {
            var member = await _context.TeamMembers.FirstOrDefaultAsync(t => t.Id == id && t.DeletedAt == null);
            if (member == null) throw new NotFoundException("Thành viên không tồn tại.");

            member.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreTeamMemberAsync(int id)
        {
            var member = await _context.TeamMembers.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == id);
            if (member == null) throw new NotFoundException("Không tìm thấy thành viên trong thùng rác.");

            member.DeletedAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TeamMemberResponse>> GetActiveTeamMembersForClientAsync()
        {
            return await _context.TeamMembers
                .Where(t => t.IsActive == true && t.DeletedAt == null)
                .AsNoTracking()
                .OrderBy(t => t.DisplayOrder)
                .Select(t => new TeamMemberResponse
                {
                    Id = t.Id,
                    FullName = t.FullName,
                    Position = t.Position,
                    AvatarUrl = t.AvatarUrl,
                    Bio = t.Bio,
                    DisplayOrder = t.DisplayOrder,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt
                }).ToListAsync();
        }
    }
}