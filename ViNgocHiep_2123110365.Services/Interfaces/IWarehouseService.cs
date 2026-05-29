using ViNgocHiep_2123110365.Services.DTOs.Filters;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Warehouses;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Warehouses;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IWarehouseService
    {
        Task<PagedResponse<WarehouseResponse>> GetWarehousesPaginationAsync(WarehouseFilter filter);

        Task<WarehouseResponse?> GetActiveWarehouseAsync();
        Task<WarehouseResponse> GetWarehouseByIdAsync(int id);
        Task<WarehouseResponse> CreateWarehouseAsync(WarehouseRequest request);
        Task<bool> UpdateWarehouseAsync(int id, WarehouseRequest request);
        Task<bool> DeleteWarehouseAsync(int id);

        Task<bool> RestoreWarehouseAsync(int id);

        Task<bool> SetActiveWarehouseAsync(int id);
    }
}