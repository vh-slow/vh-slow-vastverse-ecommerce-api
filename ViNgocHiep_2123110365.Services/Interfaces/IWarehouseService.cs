using ViNgocHiep_2123110365.Services.DTOs.Requests.Warehouses;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Warehouses;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IWarehouseService
    {
        Task<List<WarehouseResponse>> GetAllWarehousesAsync();
        Task<WarehouseResponse?> GetActiveWarehouseAsync();
        Task<WarehouseResponse> GetWarehouseByIdAsync(int id);
        Task<WarehouseResponse> CreateWarehouseAsync(WarehouseRequest request);
        Task<bool> UpdateWarehouseAsync(int id, WarehouseRequest request);
        Task<bool> DeleteWarehouseAsync(int id);
    }
}