using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Orders;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CheckoutRequest request, Guid currentUserId);
        Task<PagedResponse<OrderResponse>> GetMyOrdersAsync(PaginationFilter filter, Guid currentUserId);
        Task<OrderDetailResponse> GetOrderDetailAsync(int orderId, Guid currentUserId);

        Task<CheckoutSummaryResponse> GetCheckoutSummaryAsync(CheckoutSummaryRequest request, Guid currentUserId);

        Task<bool> CancelOrderAsync(int orderId, Guid currentUserId);

        Task<PagedResponse<OrderResponse>> GetOrdersForAdminAsync(AdminOrderFilter filter);
        Task<bool> UpdateOrderStatusAsync(int orderId, UpdateOrderStatusRequest request, Guid currentAdminId);

        Task<AdminOrderDetailResponse> GetOrderDetailForAdminAsync(int orderId);
    }
}