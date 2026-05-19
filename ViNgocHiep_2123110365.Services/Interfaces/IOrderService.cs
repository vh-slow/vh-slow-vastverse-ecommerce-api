using ViNgocHiep_2123110365.Services.DTOs.Requests.Orders;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Orders;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CheckoutRequest request, Guid currentUserId);
    }
}