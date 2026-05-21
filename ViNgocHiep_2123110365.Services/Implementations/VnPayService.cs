using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class VnPayService : IVnPayService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public VnPayService(IConfiguration configuration, ApplicationDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<string> CreatePaymentUrlAsync(int orderId, HttpContext context)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null) throw new NotFoundException("Đơn hàng không tồn tại.");

            var vnpay = new VnPayLibrary();

            vnpay.AddRequestData("vnp_Version", _configuration["VnPaySettings:Version"]!);
            vnpay.AddRequestData("vnp_Command", _configuration["VnPaySettings:Command"]!);
            vnpay.AddRequestData("vnp_TmnCode", _configuration["VnPaySettings:TmnCode"]!);

            vnpay.AddRequestData("vnp_Amount", (order.TotalAmount * 100).ToString("0"));
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", _configuration["VnPaySettings:CurrCode"]!);
            vnpay.AddRequestData("vnp_IpAddr", VnPayLibrary.GetIpAddress(context));
            vnpay.AddRequestData("vnp_Locale", _configuration["VnPaySettings:Locale"]!);

            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {order.OrderCode}");
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_TxnRef", order.Id.ToString());

            string returnUrl = _configuration["VnPaySettings:ReturnUrl"]
                               ?? throw new Exception("Thiếu cấu hình VnPay ReturnUrl");
            vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);

            string paymentUrl = vnpay.CreateRequestUrl(_configuration["VnPaySettings:BaseUrl"]!, _configuration["VnPaySettings:HashSecret"]!);

            return paymentUrl;
        }

        public async Task<string> ProcessVnPayIpnWebhookAsync(IQueryCollection queryData)
        {
            string returnContent = string.Empty;
            var vnpay = new VnPayLibrary();

            foreach (var (key, value) in queryData)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            var vnp_SecureHash = queryData["vnp_SecureHash"].ToString();
            var orderIdStr = vnpay.GetResponseData("vnp_TxnRef");
            var vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");
            var vnp_TransactionStatus = vnpay.GetResponseData("vnp_TransactionStatus");
            var vnp_TransactionNo = vnpay.GetResponseData("vnp_TransactionNo");

            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, _configuration["VnPaySettings:HashSecret"]!);
            if (!checkSignature) return "{\"RspCode\":\"97\",\"Message\":\"Invalid signature\"}";

            if (int.TryParse(orderIdStr, out int orderId))
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null) return "{\"RspCode\":\"01\",\"Message\":\"Order not found\"}";

                var payment = await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);

                decimal vnp_Amount = decimal.Parse(vnpay.GetResponseData("vnp_Amount")) / 100;
                if (order.TotalAmount != vnp_Amount) return "{\"RspCode\":\"04\",\"Message\":\"Invalid amount\"}";

                if (order.Status != OrderStatus.Pending) return "{\"RspCode\":\"02\",\"Message\":\"Order already confirmed\"}";

                if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                {
                    order.Status = OrderStatus.Confirmed;
                    if (payment != null)
                    {
                        payment.Status = PaymentStatus.Paid;
                        payment.TransactionCode = vnp_TransactionNo;
                    }

                    _context.OrderStatusHistories.Add(new OrderStatusHistory
                    {
                        OrderId = order.Id,
                        OldStatus = OrderStatus.Pending,
                        NewStatus = OrderStatus.Confirmed,
                        ChangedBy = Guid.Empty,
                        Note = $"Khách hàng thanh toán VNPay thành công. Mã GD: {vnp_TransactionNo}",
                        CreatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    order.Status = OrderStatus.PaymentFailed;
                    if (payment != null) payment.Status = PaymentStatus.Failed;

                    _context.OrderStatusHistories.Add(new OrderStatusHistory
                    {
                        OrderId = order.Id,
                        OldStatus = OrderStatus.Pending,
                        NewStatus = OrderStatus.PaymentFailed,
                        ChangedBy = Guid.Empty,
                        Note = $"VNPay báo lỗi/hủy. Mã lỗi: {vnp_ResponseCode}",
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
                                Note = $"Hoàn tồn kho tự động do thanh toán VNPay đơn {order.OrderCode} thất bại/hủy",
                                ReferenceId = order.Id,
                                CreatedBy = Guid.Empty,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                returnContent = "{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}";
            }
            else
            {
                returnContent = "{\"RspCode\":\"01\",\"Message\":\"Invalid Order ID\"}";
            }

            return returnContent;
        }
    }
}