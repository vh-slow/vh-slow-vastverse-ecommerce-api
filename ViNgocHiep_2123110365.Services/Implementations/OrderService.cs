using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Orders;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponse> CreateOrderAsync(CheckoutRequest request, Guid currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalAmount = 0;
                var orderItemsToSave = new List<OrderItem>();
                var inventoryLogsToSave = new List<InventoryTransaction>();

                foreach (var item in request.Items)
                {
                    var variant = await _context.ProductVariants
                        .Include(v => v.Product)
                        .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId && v.DeletedAt == null);

                    if (variant == null)
                        throw new NotFoundException("ProductVariant", item.ProductVariantId);

                    if (variant.StockQuantity < item.Quantity)
                        throw new BadRequestException($"Sản phẩm '{variant.Product.Name} - {variant.VariantName}' không đủ số lượng. Tồn kho hiện tại: {variant.StockQuantity}");

                    string snapshotName = $"{variant.Product.Name} - {variant.VariantName}";
                    decimal snapshotPrice = variant.Price;

                    totalAmount += snapshotPrice * item.Quantity;

                    variant.StockQuantity -= item.Quantity;
                    _context.ProductVariants.Update(variant);

                    orderItemsToSave.Add(new OrderItem
                    {
                        ProductVariantId = variant.Id,
                        Quantity = item.Quantity,
                        PriceSnapshot = snapshotPrice,
                        NameSnapshot = snapshotName,
                        CreatedAt = DateTime.UtcNow
                    });

                    inventoryLogsToSave.Add(new InventoryTransaction
                    {
                        ProductVariantId = variant.Id,
                        TransactionType = TransactionType.Out,
                        Quantity = -item.Quantity,
                        Note = "Xuất kho bán hàng",
                        CreatedBy = currentUserId,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                var addressSnapshotInfo = new
                {
                    Name = request.ReceiverName,
                    Phone = request.ReceiverPhone,
                    Province = request.Province,
                    District = request.District,
                    Ward = request.Ward,
                    Street = request.StreetDetail
                };
                string addressJson = JsonSerializer.Serialize(addressSnapshotInfo);

                var newOrder = new Order
                {
                    OrderCode = GenerateOrderCode(),
                    UserId = currentUserId,
                    ShippingFee = 30000,
                    TotalAmount = totalAmount,
                    Status = OrderStatus.Pending,
                    ShippingAddressSnapshot = addressJson,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();

                foreach (var orderItem in orderItemsToSave)
                {
                    orderItem.OrderId = newOrder.Id;
                }
                _context.OrderItems.AddRange(orderItemsToSave);

                foreach (var invLog in inventoryLogsToSave)
                {
                    invLog.ReferenceId = newOrder.Id;
                }
                _context.InventoryTransactions.AddRange(inventoryLogsToSave);

                var newPayment = new Payment
                {
                    OrderId = newOrder.Id,
                    Method = request.PaymentMethod,
                    Status = 1,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Payments.Add(newPayment);

                var statusHistory = new OrderStatusHistory
                {
                    OrderId = newOrder.Id,
                    OldStatus = OrderStatus.Pending,
                    NewStatus = OrderStatus.Pending,
                    ChangedBy = currentUserId,
                    Note = "Hệ thống ghi nhận đơn hàng mới",
                    CreatedAt = DateTime.UtcNow
                };
                _context.OrderStatusHistories.Add(statusHistory);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new OrderResponse
                {
                    Id = newOrder.Id,
                    OrderCode = newOrder.OrderCode,
                    TotalAmount = newOrder.TotalAmount,
                    ShippingFee = newOrder.ShippingFee,
                    Status = newOrder.Status.ToString(),
                    CreatedAt = newOrder.CreatedAt
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private string GenerateOrderCode()
        {
            string datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            string randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            return $"ORD-{datePart}-{randomPart}";
        }
    }
}