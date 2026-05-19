using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Products
{
    public class AdminProductFilter : PaginationFilter
    {
        public int? CategoryId { get; set; }
        public int? Status { get; set; }
        public bool? IsDeleted { get; set; }
    }
}