using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Suppliers
{
    public class SupplierFilter : PaginationFilter
    {
        public bool IsDeleted { get; set; } = false;
    }
}