using ViNgocHiep_2123110365.Services.DTOs.Requests.TeamMembers;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.TeamMembers;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ITeamMemberService
    {
        Task<PagedResponse<TeamMemberResponse>> GetTeamMembersForAdminAsync(TeamMemberFilter filter);
        Task<TeamMemberResponse> GetTeamMemberByIdAsync(int id);
        Task<TeamMemberResponse> CreateTeamMemberAsync(TeamMemberRequest request);
        Task<bool> UpdateTeamMemberAsync(int id, TeamMemberRequest request);
        Task<bool> DeleteTeamMemberAsync(int id);
        Task<bool> RestoreTeamMemberAsync(int id);

        Task<List<TeamMemberResponse>> GetActiveTeamMembersForClientAsync();
    }
}