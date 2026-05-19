using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Products
{
    public class ProductFilter : PaginationFilter
    {
        public int? CategoryId { get; set; }
        public int? Status { get; set; }
    }
}