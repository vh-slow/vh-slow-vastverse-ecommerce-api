using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Products;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponse>> GetPagedProductsAsync(ProductFilter filter);
        Task<ProductResponse> CreateProductAsync(ProductCreateRequest request, Guid currentUserId);
    }
}