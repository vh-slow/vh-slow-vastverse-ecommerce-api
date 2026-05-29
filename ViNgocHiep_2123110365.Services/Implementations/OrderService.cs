using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Shipping;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Orders;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IShippingService _shippingService;

        public OrderService(ApplicationDbContext context, IShippingService shippingService)
        {
            _context = context;
            _shippingService = shippingService;
        }

        public async Task<OrderResponse> CreateOrderAsync(CheckoutRequest request, Guid currentUserId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalItemsAmount = 0;
                var orderItemsToSave = new List<OrderItem>();
                var inventoryLogsToSave = new List<InventoryTransaction>();
                var variantIdsToBuy = new List<int>();

                var shippingItems = new List<ShippingItemRequest>();

                foreach (var item in request.Items)
                {
                    var variant = await _context.ProductVariants
                        .Include(v => v.Product)
                            .ThenInclude(p => p!.ProductImages)
                        .FirstOrDefaultAsync(v => v.Id == item.ProductVariantId && v.DeletedAt == null);

                    if (variant == null)
                        throw new NotFoundException("ProductVariant", item.ProductVariantId);

                    if (variant.StockQuantity < item.Quantity)
                        throw new BadRequestException($"Sản phẩm '{variant.Product!.Name} - {variant.VariantName}' không đủ số lượng. Tồn kho: {variant.StockQuantity}");

                    string snapshotName = $"{variant.Product.Name} - {variant.VariantName}";
                    decimal snapshotPrice = variant.Price;
                    string snapshotSku = variant.Sku;
                    string snapshotImage = variant.ImageUrl
                                           ?? variant.Product.ProductImages.FirstOrDefault(img => img.IsMain)?.ImageUrl
                                           ?? string.Empty;

                    totalItemsAmount += snapshotPrice * item.Quantity;
                    variantIdsToBuy.Add(variant.Id);

                    variant.StockQuantity -= item.Quantity;

                    orderItemsToSave.Add(new OrderItem
                    {
                        ProductVariantId = variant.Id,
                        Quantity = item.Quantity,
                        PriceSnapshot = snapshotPrice,
                        NameSnapshot = snapshotName,
                        SkuSnapshot = snapshotSku,
                        ImageSnapshot = snapshotImage,
                        CreatedAt = DateTime.UtcNow
                    });

                    inventoryLogsToSave.Add(new InventoryTransaction
                    {
                        ProductVariantId = variant.Id,
                        TransactionType = TransactionType.Out,
                        Quantity = -item.Quantity,
                        Note = "Xuất kho đặt hàng",
                        CreatedBy = currentUserId,
                        CreatedAt = DateTime.UtcNow
                    });

                    shippingItems.Add(new ShippingItemRequest
                    {
                        ProductVariantId = variant.Id,
                        Quantity = item.Quantity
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

                var shippingResponse = await _shippingService.CalculateFeeAsync(new ShippingFeeRequest
                {
                    ToDistrictId = request.ToDistrictId,
                    ToWardCode = request.ToWardCode,
                    Items = shippingItems
                });

                decimal shippingFee = shippingResponse.TotalShippingFee;

                var newOrder = new Order
                {
                    OrderCode = GenerateOrderCode(),
                    UserId = currentUserId,
                    ShippingFee = shippingFee,
                    TotalAmount = totalItemsAmount + shippingFee,
                    Status = OrderStatus.Pending,
                    ShippingAddressSnapshot = addressJson,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Orders.Add(newOrder);
                await _context.SaveChangesAsync();

                foreach (var orderItem in orderItemsToSave) orderItem.OrderId = newOrder.Id;
                _context.OrderItems.AddRange(orderItemsToSave);

                foreach (var invLog in inventoryLogsToSave) invLog.ReferenceId = newOrder.Id;
                _context.InventoryTransactions.AddRange(inventoryLogsToSave);

                var newPayment = new Payment
                {
                    OrderId = newOrder.Id,
                    Method = request.PaymentMethod,
                    Status = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Payments.Add(newPayment);

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = newOrder.Id,
                    OldStatus = OrderStatus.Pending,
                    NewStatus = OrderStatus.Pending,
                    ChangedBy = currentUserId,
                    Note = "Hệ thống ghi nhận đơn hàng mới",
                    CreatedAt = DateTime.UtcNow
                });

                var cart = await _context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == currentUserId);
                if (cart != null)
                {
                    var itemsToRemove = cart.CartItems.Where(ci => variantIdsToBuy.Contains(ci.ProductVariantId)).ToList();
                    if (itemsToRemove.Any()) _context.CartItems.RemoveRange(itemsToRemove);
                }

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

        public async Task<PagedResponse<OrderResponse>> GetMyOrdersAsync(PaginationFilter filter, Guid currentUserId)
        {
            var query = _context.Orders
                .Where(o => o.UserId == currentUserId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string searchKeyword = filter.SearchQuery.Trim();
                query = query.Where(o => o.OrderCode.Contains(searchKeyword)
                                    || o.OrderItems.Any(oi => oi.NameSnapshot.Contains(searchKeyword)));
            }

            var totalRecords = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => new OrderResponse
                {
                    Id = o.Id,
                    OrderCode = o.OrderCode,
                    TotalAmount = o.TotalAmount,
                    ShippingFee = o.ShippingFee,
                    Status = o.Status.ToString(),
                    CreatedAt = o.CreatedAt,
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductVariantId = oi.ProductVariantId,
                        Sku = oi.SkuSnapshot,
                        ProductName = oi.NameSnapshot,
                        Price = oi.PriceSnapshot,
                        Quantity = oi.Quantity,
                        ImageUrl = oi.ImageSnapshot
                    }).ToList()
                })
                .ToListAsync();

            return new PagedResponse<OrderResponse>(orders, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<OrderDetailResponse> GetOrderDetailAsync(int orderId, Guid currentUserId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payments)
                .Include(o => o.OrderStatusHistories)
                    .ThenInclude(h => h.User)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == currentUserId);

            if (order == null)
                throw new NotFoundException("Không tìm thấy đơn hàng hoặc đơn hàng không thuộc về bạn.");

            string receiverName = "N/A";
            string receiverPhone = "N/A";
            string fullAddress = "N/A";

            if (!string.IsNullOrEmpty(order.ShippingAddressSnapshot))
            {
                try
                {
                    using var doc = JsonDocument.Parse(order.ShippingAddressSnapshot);
                    var root = doc.RootElement;
                    receiverName = root.GetProperty("Name").GetString() ?? "N/A";
                    receiverPhone = root.GetProperty("Phone").GetString() ?? "N/A";
                    fullAddress = $"{root.GetProperty("Street").GetString()}, {root.GetProperty("Ward").GetString()}, {root.GetProperty("District").GetString()}, {root.GetProperty("Province").GetString()}";
                }
                catch { }
            }

            var payment = order.Payments.FirstOrDefault();

            return new OrderDetailResponse
            {
                Id = order.Id,
                OrderCode = order.OrderCode,
                TotalAmount = order.TotalAmount,
                ShippingFee = order.ShippingFee,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                ReceiverName = receiverName,
                ReceiverPhone = receiverPhone,
                ShippingAddress = fullAddress,

                PaymentMethod = payment?.Method.ToString() ?? "N/A",
                PaymentStatus = payment?.Status.ToString() ?? "N/A",
                TransactionCode = payment?.TransactionCode,

                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductVariantId = oi.ProductVariantId,
                    Sku = oi.SkuSnapshot,
                    ProductName = oi.NameSnapshot,
                    Price = oi.PriceSnapshot,
                    Quantity = oi.Quantity,
                    ImageUrl = oi.ImageSnapshot
                }).ToList(),

                StatusHistories = order.OrderStatusHistories.OrderByDescending(h => h.CreatedAt).Select(h => new OrderStatusHistoryResponse
                {
                    OldStatus = h.OldStatus.ToString(),
                    NewStatus = h.NewStatus.ToString(),
                    Note = h.Note,
                    ChangedByName = h.ChangedBy == Guid.Empty
                                    ? "Hệ thống tự động"
                                    : (h.User != null ? h.User.Name : "Unknown"),
                    CreatedAt = h.CreatedAt
                }).ToList()
            };
        }

        public async Task<CheckoutSummaryResponse> GetCheckoutSummaryAsync(CheckoutSummaryRequest request, Guid currentUserId)
        {
            decimal subtotal = 0;
            var itemsResponse = new List<OrderItemDto>();
            var shippingItems = new List<ShippingItemRequest>();

            foreach (var item in request.Items)
            {
                var variant = await _context.ProductVariants
                    .Include(pv => pv.Product)
                    .FirstOrDefaultAsync(pv => pv.Id == item.ProductVariantId && pv.DeletedAt == null);

                if (variant == null)
                    throw new BadRequestException($"Sản phẩm với mã {item.ProductVariantId} không tồn tại.");

                if (item.Quantity > variant.StockQuantity)
                    throw new BadRequestException($"Sản phẩm '{variant.Product!.Name} - {variant.VariantName}' chỉ còn {variant.StockQuantity} cái, không đủ để thanh toán.");

                decimal itemTotal = item.Quantity * variant.Price;
                subtotal += itemTotal;

                itemsResponse.Add(new OrderItemDto
                {
                    ProductVariantId = variant.Id,
                    Sku = variant.Sku,
                    ProductName = $"{variant.Product!.Name} - {variant.VariantName}",
                    Price = variant.Price,
                    Quantity = item.Quantity,
                    ImageUrl = variant.ImageUrl ?? ""
                });

                shippingItems.Add(new ShippingItemRequest
                {
                    ProductVariantId = variant.Id,
                    Quantity = item.Quantity
                });
            }

            decimal shippingFee = 0;

            if (request.ToDistrictId > 0 && !string.IsNullOrEmpty(request.ToWardCode))
            {
                var shippingResponse = await _shippingService.CalculateFeeAsync(new ShippingFeeRequest
                {
                    ToDistrictId = request.ToDistrictId,
                    ToWardCode = request.ToWardCode,
                    Items = shippingItems
                });
                shippingFee = shippingResponse.TotalShippingFee;
            }

            return new CheckoutSummaryResponse
            {
                SelectedItems = itemsResponse,
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                TotalAmount = subtotal + shippingFee
            };
        }

        private async Task ProcessOrderCancellationAndRefundStockAsync(Order order, Guid changedBy, string reason)
        {
            var oldStatus = order.Status;
            order.Status = OrderStatus.Canceled;
            order.UpdatedAt = DateTime.UtcNow;

            _context.OrderStatusHistories.Add(new OrderStatusHistory
            {
                OrderId = order.Id,
                OldStatus = oldStatus,
                NewStatus = OrderStatus.Canceled,
                ChangedBy = changedBy,
                Note = reason,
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
                        Note = $"Hoàn tồn kho do hủy đơn hàng {order.OrderCode}",
                        ReferenceId = order.Id,
                        CreatedBy = changedBy,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        public async Task<bool> CancelOrderAsync(int orderId, Guid currentUserId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == currentUserId);

            if (order == null) throw new NotFoundException("Đơn hàng không tồn tại.");

            if (order.Status != OrderStatus.Pending)
                throw new BadRequestException("Không thể hủy đơn hàng đã được xử lý hoặc giao đi.");

            await ProcessOrderCancellationAndRefundStockAsync(order, currentUserId, "Khách hàng tự hủy đơn");
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResponse<OrderResponse>> GetOrdersForAdminAsync(AdminOrderFilter filter)
        {
            var query = _context.Orders.AsNoTracking();

            if (filter.Status.HasValue)
            {
                query = query.Where(o => o.Status == filter.Status.Value);
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(o => o.CreatedAt <= filter.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string kw = filter.SearchQuery.Trim();
                query = query.Where(o => o.OrderCode.Contains(kw)
                                      || o.ShippingAddressSnapshot.Contains(kw));
            }

            var totalRecords = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => new OrderResponse
                {
                    Id = o.Id,
                    OrderCode = o.OrderCode,
                    TotalAmount = o.TotalAmount,
                    ShippingFee = o.ShippingFee,
                    Status = o.Status.ToString(),
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return new PagedResponse<OrderResponse>(orders, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusRequest request, Guid currentAdminId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) throw new NotFoundException("Đơn hàng không tồn tại.");

            if (order.Status == OrderStatus.Canceled)
                throw new BadRequestException("Không thể thay đổi trạng thái của đơn hàng đã hủy.");

            if (order.Status == OrderStatus.Delivered)
                throw new BadRequestException("Không thể thay đổi trạng thái của đơn hàng đã giao thành công.");

            if (request.NewStatus == OrderStatus.Canceled)
            {
                await ProcessOrderCancellationAndRefundStockAsync(order, currentAdminId, request.Note);
            }
            else
            {
                var oldStatus = order.Status;
                order.Status = request.NewStatus;
                order.UpdatedAt = DateTime.UtcNow;

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.Id,
                    OldStatus = oldStatus,
                    NewStatus = request.NewStatus,
                    ChangedBy = currentAdminId,
                    Note = request.Note,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<AdminOrderDetailResponse> GetOrderDetailForAdminAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Include(o => o.Payments)
                .Include(o => o.OrderStatusHistories)
                    .ThenInclude(h => h.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new NotFoundException("Đơn hàng không tồn tại trên hệ thống.");

            string receiverName = "N/A";
            string receiverPhone = "N/A";
            string fullAddress = "N/A";

            if (!string.IsNullOrEmpty(order.ShippingAddressSnapshot))
            {
                try
                {
                    using var doc = JsonDocument.Parse(order.ShippingAddressSnapshot);
                    var root = doc.RootElement;
                    receiverName = root.GetProperty("Name").GetString() ?? "N/A";
                    receiverPhone = root.GetProperty("Phone").GetString() ?? "N/A";
                    fullAddress = $"{root.GetProperty("Street").GetString()}, {root.GetProperty("Ward").GetString()}, {root.GetProperty("District").GetString()}, {root.GetProperty("Province").GetString()}";
                }
                catch { }
            }

            var payment = order.Payments.FirstOrDefault();

            return new AdminOrderDetailResponse
            {
                Id = order.Id,
                OrderCode = order.OrderCode,
                TotalAmount = order.TotalAmount,
                ShippingFee = order.ShippingFee,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                ReceiverName = receiverName,
                ReceiverPhone = receiverPhone,
                ShippingAddress = fullAddress,
                PaymentMethod = payment?.Method.ToString() ?? "N/A",
                PaymentStatus = payment?.Status.ToString() ?? "N/A",
                TransactionCode = payment?.TransactionCode,

                CustomerAccount = new OrderUserDto
                {
                    UserId = order.User.Id,
                    Name = order.User.Name,
                    Email = order.User.Email,
                    Phone = order.User.Phone,
                    AccountStatus = order.User.Status.ToString()
                },

                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductVariantId = oi.ProductVariantId,
                    Sku = oi.SkuSnapshot,
                    ProductName = oi.NameSnapshot,
                    Price = oi.PriceSnapshot,
                    Quantity = oi.Quantity,
                    ImageUrl = oi.ImageSnapshot
                }).ToList(),

                StatusHistories = order.OrderStatusHistories.OrderByDescending(h => h.CreatedAt).Select(h => new OrderStatusHistoryResponse
                {
                    OldStatus = h.OldStatus.ToString(),
                    NewStatus = h.NewStatus.ToString(),
                    Note = h.Note,
                    ChangedByName = h.ChangedBy == Guid.Empty
                                    ? "Hệ thống tự động"
                                    : (h.User != null ? h.User.Name : "Unknown"),
                    CreatedAt = h.CreatedAt
                }).ToList()
            };
        }

        private string GenerateOrderCode()
        {
            string datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            string randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
            return $"ORD-{datePart}-{randomPart}";
        }
    }
}