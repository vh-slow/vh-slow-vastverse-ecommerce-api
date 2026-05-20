using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Interfaces;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Cart;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Cart;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public CartService(ApplicationDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        private Guid GetUserId()
        {
            var userId = _currentUserService.UserId;
            if (userId == null || userId == Guid.Empty)
                throw new UnauthorizedException("Vui lòng đăng nhập để sử dụng giỏ hàng.");
            return userId.Value;
        }

        private async Task<Cart> GetOrCreateCartAsync(Guid userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.ProductVariant)
                .ThenInclude(pv => pv!.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }
            return cart;
        }

        public async Task<CartResponse> GetMyCartAsync()
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);
            return MapToResponse(cart);
        }

        public async Task<CartResponse> AddToCartAsync(AddToCartRequest request)
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);

            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == request.ProductVariantId && v.DeletedAt == null && v.Product!.DeletedAt == null && v.Product.Status == 1);

            if (variant == null)
                throw new NotFoundException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductVariantId == request.ProductVariantId);

            if (existingItem != null)
            {
                int newQuantity = existingItem.Quantity + request.Quantity;
                if (newQuantity > variant.StockQuantity)
                    throw new BadRequestException($"Không đủ tồn kho. Sản phẩm chỉ còn {variant.StockQuantity} cái.");

                existingItem.Quantity = newQuantity;
                existingItem.UnitPrice = variant.Price;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                if (request.Quantity > variant.StockQuantity)
                    throw new BadRequestException($"Không đủ tồn kho. Sản phẩm chỉ còn {variant.StockQuantity} cái.");

                cart.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductVariantId = request.ProductVariantId,
                    Quantity = request.Quantity,
                    UnitPrice = variant.Price,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return MapToResponse(cart);
        }

        public async Task<CartResponse> UpdateCartItemAsync(int cartItemId, UpdateCartItemRequest request)
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);

            var itemToUpdate = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (itemToUpdate == null)
                throw new NotFoundException("CartItem", cartItemId);

            if (request.Quantity == 0)
            {
                _context.CartItems.Remove(itemToUpdate);
                await _context.SaveChangesAsync();
                return MapToResponse(cart);
            }

            if (request.Quantity > itemToUpdate.ProductVariant!.StockQuantity)
                throw new BadRequestException($"Không đủ tồn kho. Sản phẩm chỉ còn {itemToUpdate.ProductVariant.StockQuantity} cái.");

            itemToUpdate.Quantity = request.Quantity;
            itemToUpdate.UnitPrice = itemToUpdate.ProductVariant.Price;
            itemToUpdate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToResponse(cart);
        }

        public async Task<CartResponse> MergeCartAsync(List<AddToCartRequest> guestCartItems)
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);

            if (guestCartItems == null || !guestCartItems.Any())
                return MapToResponse(cart);

            foreach (var guestItem in guestCartItems)
            {
                var variant = await _context.ProductVariants
                    .Include(v => v.Product)
                    .FirstOrDefaultAsync(v => v.Id == guestItem.ProductVariantId && v.DeletedAt == null && v.Product!.DeletedAt == null && v.Product.Status == 1);

                if (variant == null) continue;

                var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductVariantId == guestItem.ProductVariantId);

                if (existingItem != null)
                {
                    int newQuantity = existingItem.Quantity + guestItem.Quantity;
                    existingItem.Quantity = Math.Min(newQuantity, variant.StockQuantity);
                    existingItem.UnitPrice = variant.Price;
                    existingItem.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    int addedQty = Math.Min(guestItem.Quantity, variant.StockQuantity);
                    if (addedQty > 0)
                    {
                        cart.CartItems.Add(new CartItem
                        {
                            CartId = cart.Id,
                            ProductVariantId = guestItem.ProductVariantId,
                            Quantity = addedQty,
                            UnitPrice = variant.Price,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return MapToResponse(cart);
        }

        public async Task<bool> RemoveFromCartAsync(int cartItemId)
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);

            var itemToRemove = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (itemToRemove == null)
                throw new NotFoundException("CartItem", cartItemId);

            _context.CartItems.Remove(itemToRemove);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearMyCartAsync()
        {
            var userId = GetUserId();
            var cart = await GetOrCreateCartAsync(userId);

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();
            return true;
        }

        private CartResponse MapToResponse(Cart cart)
        {
            return new CartResponse
            {
                Id = cart.Id,
                Items = cart.CartItems.Select(ci => new CartItemResponse
                {
                    Id = ci.Id,
                    ProductVariantId = ci.ProductVariantId,
                    ProductName = ci.ProductVariant?.Product?.Name ?? "N/A",
                    VariantName = ci.ProductVariant?.VariantName ?? "N/A",
                    ImageUrl = ci.ProductVariant?.ImageUrl ?? ci.ProductVariant?.Product?.ProductImages.FirstOrDefault(img => img.IsMain)?.ImageUrl ?? "",
                    UnitPrice = ci.UnitPrice,
                    Quantity = ci.Quantity
                }).ToList()
            };
        }
    }
}