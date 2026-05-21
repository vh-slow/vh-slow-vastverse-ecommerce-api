using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Inventory;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;

        public InventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<InventoryTransactionResponse>> GetVariantInventoryLogsAsync(int variantId, PaginationFilter filter)
        {
            var query = _context.InventoryTransactions
                .Include(i => i.User)
                .Where(i => i.ProductVariantId == variantId)
                .AsNoTracking();

            var totalRecords = await query.CountAsync();

            var logs = await query
                .OrderByDescending(i => i.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(i => new InventoryTransactionResponse
                {
                    Id = i.Id,
                    TransactionType = i.TransactionType.ToString(),
                    Quantity = i.Quantity,
                    ReferenceId = i.ReferenceId,
                    Note = i.Note,
                    CreatorName = i.CreatedBy == Guid.Empty
                                  ? "Hệ thống tự động"
                                  : (i.User != null ? i.User.Name : "Không xác định"),
                    CreatedAt = i.CreatedAt
                })
                .ToListAsync();

            return new PagedResponse<InventoryTransactionResponse>(logs, filter.PageNumber, filter.PageSize, totalRecords);
        }
    }
}