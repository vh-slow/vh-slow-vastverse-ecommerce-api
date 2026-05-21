using ViNgocHiep_2123110365.Services.DTOs.Requests.Suppliers;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Suppliers;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ISupplierService
    {
        Task<PagedResponse<SupplierResponse>> GetSuppliersAsync(SupplierFilter filter);
        Task<SupplierResponse> GetSupplierByIdAsync(int id);
        Task<SupplierResponse> CreateSupplierAsync(SupplierRequest request);
        Task<bool> UpdateSupplierAsync(int id, SupplierRequest request);
        Task<bool> DeleteSupplierAsync(int id);
        Task<bool> RestoreSupplierAsync(int id);
        Task<List<SupplierResponse>> GetAllActiveSuppliersForClientAsync();
    }
}