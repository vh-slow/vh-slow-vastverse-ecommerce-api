using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.StockIns;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.StockIns;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class StockInService : IStockInService
    {
        private readonly ApplicationDbContext _context;

        public StockInService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StockInResponse> CreateStockInAsync(CreateStockInRequest request, Guid currentAdminId)
        {
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == request.SupplierId);
            if (supplier == null) throw new NotFoundException("Nhà cung cấp không tồn tại.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalAmount = 0;
                var stockInDetailsToSave = new List<StockInDetail>();
                var inventoryLogsToSave = new List<InventoryTransaction>();

                foreach (var item in request.Items)
                {
                    var variant = await _context.ProductVariants
                        .Include(v => v.Product)
                        .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId && v.DeletedAt == null);

                    if (variant == null)
                        throw new NotFoundException($"Không tìm thấy sản phẩm với ID biến thể: {item.ProductVariantId}");

                    totalAmount += item.Quantity * item.ImportPrice;

                    variant.StockQuantity += item.Quantity;
                    _context.ProductVariants.Update(variant);

                    stockInDetailsToSave.Add(new StockInDetail
                    {
                        ProductVariantId = variant.Id,
                        Quantity = item.Quantity,
                        ImportPrice = item.ImportPrice,
                        CreatedAt = DateTime.UtcNow
                    });

                    inventoryLogsToSave.Add(new InventoryTransaction
                    {
                        ProductVariantId = variant.Id,
                        TransactionType = TransactionType.In,
                        Quantity = item.Quantity,
                        Note = $"Nhập kho từ nhà cung cấp: {supplier.Name}",
                        CreatedBy = currentAdminId,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                var newStockIn = new StockIn
                {
                    SupplierId = request.SupplierId,
                    UserId = currentAdminId,
                    TotalAmount = totalAmount,
                    Note = request.Note,
                    CreatedAt = DateTime.UtcNow
                };

                _context.StockIns.Add(newStockIn);
                await _context.SaveChangesAsync();

                foreach (var detail in stockInDetailsToSave) detail.StockInId = newStockIn.Id;
                _context.StockInDetails.AddRange(stockInDetailsToSave);

                foreach (var log in inventoryLogsToSave) log.ReferenceId = newStockIn.Id;
                _context.InventoryTransactions.AddRange(inventoryLogsToSave);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var currentUser = await _context.Users.FindAsync(currentAdminId);
                return new StockInResponse
                {
                    Id = newStockIn.Id,
                    SupplierName = supplier.Name,
                    CreatorName = currentUser?.Name ?? "Unknown",
                    TotalAmount = newStockIn.TotalAmount,
                    Note = newStockIn.Note,
                    CreatedAt = newStockIn.CreatedAt
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<PagedResponse<StockInResponse>> GetStockInsAsync(AdminStockInFilter filter)
        {
            var query = _context.StockIns
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .AsNoTracking();

            if (filter.SupplierId.HasValue)
                query = query.Where(s => s.SupplierId == filter.SupplierId.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(s => s.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(s => s.CreatedAt <= filter.ToDate.Value);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string kw = filter.SearchQuery.Trim();
                query = query.Where(s => s.Supplier!.Name.Contains(kw) || (s.Note != null && s.Note.Contains(kw)));
            }

            var totalRecords = await query.CountAsync();

            var stockIns = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => new StockInResponse
                {
                    Id = s.Id,
                    SupplierName = s.Supplier!.Name,
                    CreatorName = s.User!.Name,
                    TotalAmount = s.TotalAmount,
                    Note = s.Note,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            return new PagedResponse<StockInResponse>(stockIns, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<StockInDetailResponse> GetStockInDetailAsync(int id)
        {
            var stockIn = await _context.StockIns
                .Include(s => s.Supplier)
                .Include(s => s.User)
                .Include(s => s.StockInDetails)
                    .ThenInclude(sd => sd.ProductVariant)
                        .ThenInclude(pv => pv!.Product)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stockIn == null) throw new NotFoundException("Phiếu nhập kho không tồn tại.");

            return new StockInDetailResponse
            {
                Id = stockIn.Id,
                SupplierName = stockIn.Supplier!.Name,
                CreatorName = stockIn.User!.Name,
                TotalAmount = stockIn.TotalAmount,
                Note = stockIn.Note,
                CreatedAt = stockIn.CreatedAt,
                Items = stockIn.StockInDetails.Select(sd => new StockInItemResponse
                {
                    ProductVariantId = sd.ProductVariantId,
                    Sku = sd.ProductVariant!.Sku,
                    ProductName = $"{sd.ProductVariant.Product!.Name} - {sd.ProductVariant.VariantName}",
                    ImageUrl = sd.ProductVariant.ImageUrl,
                    Quantity = sd.Quantity,
                    ImportPrice = sd.ImportPrice
                }).ToList()
            };
        }
    }
}