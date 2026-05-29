using Microsoft.AspNetCore.Http;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Products;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponse>> GetProductsForClientAsync(ClientProductFilter filter, Guid? userId);
        Task<PagedResponse<ProductResponse>> GetProductsForAdminAsync(AdminProductFilter filter);

        Task<ProductResponse> CreateProductAsync(ProductCreateRequest request, Guid currentUserId);

        Task<ProductAdminDetailResponse> GetProductByIdAsync(int id);

        Task<bool> UpdateProductAsync(int id, ProductUpdateRequest request);

        Task<bool> DeleteProductAsync(int id);

        Task<List<string>> UploadProductImagesAsync(int productId, List<IFormFile> images);

        Task<List<string>> GetSearchSuggestionsAsync(string searchQuery, int limit = 5);

        Task<PriceRangeResponse> GetProductPriceRangeAsync(ClientProductFilter filter);

        Task<ProductDetailResponse> GetProductDetailForClientAsync(string slug);

        Task<bool> RestoreProductAsync(int id);
    }
}