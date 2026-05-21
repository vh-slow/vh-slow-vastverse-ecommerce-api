using ViNgocHiep_2123110365.Services.DTOs.Requests.Categories;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Categories;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<PagedResponse<CategoryResponse>> GetCategoriesAsync(CategoryFilter filter);
        Task<CategoryResponse> GetCategoryByIdAsync(int id);
        Task<CategoryResponse> CreateCategoryAsync(CategoryRequest request);
        Task<bool> UpdateCategoryAsync(int id, CategoryRequest request);
        Task<bool> DeleteCategoryAsync(int id);
        Task<bool> RestoreCategoryAsync(int id);
        Task<List<CategoryResponse>> GetParentCategoriesAsync(string? searchQuery);

        Task<List<CategoryResponse>> GetChildCategoriesAsync(string? searchQuery);

        Task<List<CategoryResponse>> GetCategoryTreeAsync();
    }
}