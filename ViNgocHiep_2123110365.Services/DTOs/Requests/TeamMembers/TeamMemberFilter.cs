using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.TeamMembers
{
    public class TeamMemberFilter : PaginationFilter
    {
        public bool? IsActive { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}