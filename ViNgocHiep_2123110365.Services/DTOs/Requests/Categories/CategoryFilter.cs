using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Categories
{
    public class CategoryFilter : PaginationFilter
    {
        public bool IsDeleted { get; set; } = false;
    }
}