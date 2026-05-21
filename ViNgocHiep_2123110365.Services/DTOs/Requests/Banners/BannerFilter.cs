using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Banners
{
    public class BannerFilter : PaginationFilter
    {
        public BannerPlacement? Placement { get; set; }
        public bool? IsActive { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}