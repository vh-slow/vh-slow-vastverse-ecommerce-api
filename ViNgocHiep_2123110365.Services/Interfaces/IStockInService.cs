using ViNgocHiep_2123110365.Services.DTOs.Requests.StockIns;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.StockIns;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IStockInService
    {
        Task<StockInResponse> CreateStockInAsync(CreateStockInRequest request, Guid currentAdminId);
        Task<PagedResponse<StockInResponse>> GetStockInsAsync(AdminStockInFilter filter);
        Task<StockInDetailResponse> GetStockInDetailAsync(int id);
    }
}