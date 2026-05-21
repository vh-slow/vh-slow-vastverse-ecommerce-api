using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Inventory;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<PagedResponse<InventoryTransactionResponse>> GetVariantInventoryLogsAsync(int variantId, PaginationFilter filter);
    }
}