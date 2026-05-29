using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Banners;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Banners;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class BannerService : IBannerService
    {
        private readonly ApplicationDbContext _context;

        public BannerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<BannerResponse>> GetBannersForAdminAsync(BannerFilter filter)
        {
            var query = _context.Banners.IgnoreQueryFilters().AsNoTracking();

            if (filter.IsDeleted) query = query.Where(b => b.DeletedAt != null);
            else query = query.Where(b => b.DeletedAt == null);

            if (filter.Placement.HasValue) query = query.Where(b => b.Placement == filter.Placement.Value);
            if (filter.IsActive.HasValue) query = query.Where(b => b.IsActive == filter.IsActive.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim();
                query = query.Where(b => (b.Title != null && b.Title.Contains(kw)) || (b.Subtitle != null && b.Subtitle.Contains(kw)));
            }

            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderBy(b => b.Placement)
                .ThenBy(b => b.DisplayOrder)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(b => new BannerResponse
                {
                    Id = b.Id,
                    Placement = b.Placement.ToString(),
                    PlacementId = (int)b.Placement,
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    Subtitle = b.Subtitle,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    VideoUrl = b.VideoUrl,
                    ButtonText = b.ButtonText,
                    LinkUrl = b.LinkUrl,
                    CreatedAt = b.CreatedAt
                }).ToListAsync();

            return new PagedResponse<BannerResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<BannerResponse> GetBannerByIdAsync(int id)
        {
            var banner = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id);
            if (banner == null) throw new NotFoundException("Banner không tồn tại.");

            return new BannerResponse
            {
                Id = banner.Id,
                Placement = banner.Placement.ToString(),
                PlacementId = (int)banner.Placement,
                DisplayOrder = banner.DisplayOrder,
                IsActive = banner.IsActive,
                Subtitle = banner.Subtitle,
                Title = banner.Title,
                Description = banner.Description,
                ImageUrl = banner.ImageUrl,
                VideoUrl = banner.VideoUrl,
                ButtonText = banner.ButtonText,
                LinkUrl = banner.LinkUrl,
                CreatedAt = banner.CreatedAt
            };
        }

        public async Task<BannerResponse> CreateBannerAsync(BannerRequest request)
        {
            var banner = new Banner
            {
                Placement = request.Placement,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive,
                Subtitle = request.Subtitle,
                Title = request.Title,
                Description = request.Description,
                ButtonText = request.ButtonText,
                LinkUrl = request.LinkUrl,
                CreatedAt = DateTime.UtcNow
            };

            if (request.ImageFile != null)
                banner.ImageUrl = await FileHelper.UploadFileAsync(request.ImageFile, "banners/images");

            if (request.VideoFile != null)
                banner.VideoUrl = await FileHelper.UploadFileAsync(request.VideoFile, "banners/videos");

            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();

            return await GetBannerByIdAsync(banner.Id);
        }

        public async Task<bool> UpdateBannerAsync(int id, BannerRequest request)
        {
            var banner = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);
            if (banner == null) throw new NotFoundException("Banner không tồn tại hoặc đã bị xóa.");

            banner.Placement = request.Placement;
            banner.DisplayOrder = request.DisplayOrder;
            banner.IsActive = request.IsActive;
            banner.Subtitle = request.Subtitle;
            banner.Title = request.Title;
            banner.Description = request.Description;
            banner.ButtonText = request.ButtonText;
            banner.LinkUrl = request.LinkUrl;
            banner.UpdatedAt = DateTime.UtcNow;

            if (request.ImageFile != null)
            {
                var newImage = await FileHelper.UploadFileAsync(request.ImageFile, "banners/images");
                if (!string.IsNullOrEmpty(newImage)) banner.ImageUrl = newImage;
            }

            if (request.VideoFile != null)
            {
                var newVideo = await FileHelper.UploadFileAsync(request.VideoFile, "banners/videos");
                if (!string.IsNullOrEmpty(newVideo)) banner.VideoUrl = newVideo;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteBannerAsync(int id)
        {
            var banner = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);
            if (banner == null) throw new NotFoundException("Banner không tồn tại.");

            banner.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreBannerAsync(int id)
        {
            var banner = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt != null);
            if (banner == null) throw new NotFoundException("Không tìm thấy Banner trong thùng rác.");

            banner.DeletedAt = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BannerResponse>> GetActiveBannersForClientAsync(BannerPlacement placement)
        {
            return await _context.Banners
                .Where(b => b.Placement == placement && b.IsActive == true && b.DeletedAt == null)
                .AsNoTracking()
                .OrderBy(b => b.DisplayOrder)
                .Select(b => new BannerResponse
                {
                    Id = b.Id,
                    Placement = b.Placement.ToString(),
                    PlacementId = (int)b.Placement,
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    Subtitle = b.Subtitle,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    VideoUrl = b.VideoUrl,
                    ButtonText = b.ButtonText,
                    LinkUrl = b.LinkUrl,
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync();
        }
    }
}