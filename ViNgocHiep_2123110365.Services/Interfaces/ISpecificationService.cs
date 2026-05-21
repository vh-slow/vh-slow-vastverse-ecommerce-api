using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Specifications;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Specifications;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ISpecificationService
    {
        Task<PagedResponse<SpecificationResponse>> GetSpecificationsAsync(PaginationFilter filter);
        Task<SpecificationResponse> GetSpecificationByIdAsync(int id);
        Task<SpecificationResponse> CreateSpecificationAsync(SpecificationRequest request);
        Task<bool> UpdateSpecificationAsync(int id, SpecificationRequest request);
        Task<bool> DeleteSpecificationAsync(int id);

        Task<List<ProductSpecResponse>> GetSpecsByProductIdAsync(int productId);
        Task<bool> UpdateProductSpecsAsync(int productId, List<ProductSpecRequest> requests);
    }
}