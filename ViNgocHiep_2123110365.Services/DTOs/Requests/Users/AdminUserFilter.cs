using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Users
{
    public class AdminUserFilter : PaginationFilter
    {
        public int? RoleId { get; set; }
        public UserStatus? Status { get; set; }
    }
}