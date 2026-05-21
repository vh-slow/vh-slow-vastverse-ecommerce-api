using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.StockIns
{
    public class AdminStockInFilter : PaginationFilter
    {
        public int? SupplierId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}