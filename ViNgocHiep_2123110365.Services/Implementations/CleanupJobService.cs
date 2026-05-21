using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class CleanupJobService : ICleanupJobService
    {
        private readonly ApplicationDbContext _context;

        public CleanupJobService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CleanExpiredOrdersAndOtpsAsync()
        {
            var expirationTime = DateTime.UtcNow.AddMinutes(-15);

            var expiredOrders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.Status == OrderStatus.Pending && o.CreatedAt <= expirationTime)
                .ToListAsync();

            if (expiredOrders.Any())
            {
                foreach (var order in expiredOrders)
                {
                    using var transaction = await _context.Database.BeginTransactionAsync();
                    try
                    {
                        order.Status = OrderStatus.PaymentFailed;
                        order.UpdatedAt = DateTime.UtcNow;

                        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == order.Id);
                        if (payment != null)
                        {
                            payment.Status = PaymentStatus.Failed;
                            payment.UpdatedAt = DateTime.UtcNow;
                        }

                        _context.OrderStatusHistories.Add(new OrderStatusHistory
                        {
                            OrderId = order.Id,
                            OldStatus = OrderStatus.Pending,
                            NewStatus = OrderStatus.PaymentFailed,
                            ChangedBy = Guid.Empty,
                            Note = "Hệ thống tự động hủy đơn do hết thời gian chờ thanh toán (15 phút)",
                            CreatedAt = DateTime.UtcNow
                        });

                        foreach (var item in order.OrderItems)
                        {
                            var variant = await _context.ProductVariants.FirstOrDefaultAsync(v => v.Id == item.ProductVariantId);
                            if (variant != null)
                            {
                                variant.StockQuantity += item.Quantity;
                                _context.ProductVariants.Update(variant);

                                _context.InventoryTransactions.Add(new InventoryTransaction
                                {
                                    ProductVariantId = variant.Id,
                                    TransactionType = TransactionType.In,
                                    Quantity = item.Quantity,
                                    Note = $"Hoàn tồn kho tự động từ đơn hàng rác {order.OrderCode}",
                                    ReferenceId = order.Id,
                                    CreatedBy = Guid.Empty,
                                    CreatedAt = DateTime.UtcNow
                                });
                            }
                        }

                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        continue;
                    }
                }
            }

            // delete expired OTPs
            var expiredOtps = await _context.PasswordResets
                .Where(p => p.ExpiresAt <= DateTime.UtcNow || p.IsUsed)
                .ToListAsync();

            if (expiredOtps.Any())
            {
                _context.PasswordResets.RemoveRange(expiredOtps);
                await _context.SaveChangesAsync();
            }
        }
    }
}