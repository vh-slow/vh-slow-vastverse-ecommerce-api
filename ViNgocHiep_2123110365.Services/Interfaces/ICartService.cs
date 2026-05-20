using ViNgocHiep_2123110365.Services.DTOs.Requests.Cart;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Cart;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ICartService
    {
        Task<CartResponse> GetMyCartAsync();
        Task<CartResponse> AddToCartAsync(AddToCartRequest request);
        Task<CartResponse> UpdateCartItemAsync(int cartItemId, UpdateCartItemRequest request);
        Task<bool> RemoveFromCartAsync(int cartItemId);
        Task<bool> ClearMyCartAsync();
        Task<CartResponse> MergeCartAsync(List<AddToCartRequest> guestCartItems);
    }
}