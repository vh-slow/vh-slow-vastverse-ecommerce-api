using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Categories;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Categories;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        private const string CACHE_KEY_TREE = "Category_Tree";
        private const string CACHE_KEY_CHILDREN = "Category_Children";
        private const string CACHE_KEY_PARENTS = "Category_Parents";

        public CategoryService(ApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        private async Task ClearCategoryCachesAsync()
        {
            await _cacheService.RemoveDataAsync(CACHE_KEY_TREE);
            await _cacheService.RemoveDataAsync(CACHE_KEY_CHILDREN);
            await _cacheService.RemoveDataAsync(CACHE_KEY_PARENTS);
        }

        private async Task ValidateTwoLevelHierarchyAsync(int? parentId, int? currentCategoryId = null)
        {
            if (!parentId.HasValue) return;

            if (currentCategoryId.HasValue && parentId.Value == currentCategoryId.Value)
                throw new BadRequestException("Danh mục không thể tự làm cha của chính nó.");

            var parentCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == parentId.Value && c.DeletedAt == null);
            if (parentCategory == null)
                throw new NotFoundException("Danh mục cha không tồn tại hoặc đã bị xóa.");

            if (parentCategory.ParentId != null)
                throw new BadRequestException("Hệ thống chỉ hỗ trợ tối đa 2 cấp danh mục. Không thể chọn danh mục con làm danh mục cha.");

            if (currentCategoryId.HasValue)
            {
                bool hasChildren = await _context.Categories.AnyAsync(c => c.ParentId == currentCategoryId.Value && c.DeletedAt == null);
                if (hasChildren)
                    throw new BadRequestException("Danh mục này đang chứa danh mục khác. Phải di chuyển toàn bộ danh mục con hiện tại trước khi set thành danh mục con.");
            }
        }

        public async Task<PagedResponse<CategoryResponse>> GetCategoriesAsync(CategoryFilter filter)
        {
            var query = _context.Categories.Include(c => c.ParentCategory).AsNoTracking();

            if (filter.IsDeleted) query = query.Where(c => c.DeletedAt != null);
            else query = query.Where(c => c.DeletedAt == null);

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var kw = filter.SearchQuery.Trim();
                query = query.Where(c => c.Name.Contains(kw) || c.Slug.Contains(kw));
            }

            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Image = c.Image,
                    ParentId = c.ParentId,
                    ParentName = c.ParentCategory != null ? c.ParentCategory.Name : null,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            return new PagedResponse<CategoryResponse>(items, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<CategoryResponse> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.ParentCategory)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) throw new NotFoundException("Danh mục không tồn tại.");

            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Image = category.Image,
                ParentId = category.ParentId,
                ParentName = category.ParentCategory?.Name,
                CreatedAt = category.CreatedAt
            };
        }

        public async Task<CategoryResponse> CreateCategoryAsync(CategoryRequest request)
        {
            if (request.ParentId.HasValue)
            {
                await ValidateTwoLevelHierarchyAsync(request.ParentId.Value);
            }

            string baseSlug = StringHelper.GenerateSlug(request.Name);
            string finalSlug = baseSlug;
            int counter = 1;

            while (await _context.Categories.AnyAsync(c => c.Slug == finalSlug))
            {
                finalSlug = $"{baseSlug}-{counter}";
                counter++;
            }

            var category = new Category
            {
                Name = request.Name,
                Slug = finalSlug,
                ParentId = request.ParentId,
                CreatedAt = DateTime.UtcNow
            };

            if (request.ImageFile != null)
                category.Image = await FileHelper.UploadFileAsync(request.ImageFile, "categories");

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            await ClearCategoryCachesAsync();

            return await GetCategoryByIdAsync(category.Id);
        }

        public async Task<bool> UpdateCategoryAsync(int id, CategoryRequest request)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
            if (category == null) throw new NotFoundException("Danh mục không tồn tại hoặc đã bị xóa.");

            if (request.ParentId.HasValue)
            {
                await ValidateTwoLevelHierarchyAsync(request.ParentId.Value, id);
            }

            if (category.Name != request.Name)
            {
                string baseSlug = StringHelper.GenerateSlug(request.Name);
                string finalSlug = baseSlug;
                int counter = 1;

                while (await _context.Categories.AnyAsync(c => c.Slug == finalSlug && c.Id != id))
                {
                    finalSlug = $"{baseSlug}-{counter}";
                    counter++;
                }
                category.Slug = finalSlug;
            }

            category.Name = request.Name;
            category.ParentId = request.ParentId;
            category.UpdatedAt = DateTime.UtcNow;

            if (request.ImageFile != null)
            {
                var newImage = await FileHelper.UploadFileAsync(request.ImageFile, "categories");
                if (!string.IsNullOrEmpty(newImage))
                {
                    category.Image = newImage;
                }
            }

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            await ClearCategoryCachesAsync();

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
            if (category == null) throw new NotFoundException("Danh mục không tồn tại.");

            bool hasActiveChildren = await _context.Categories.AnyAsync(c => c.ParentId == id && c.DeletedAt == null);
            if (hasActiveChildren)
                throw new BadRequestException("Không thể xóa danh mục đang chứa các danh mục con. Vui lòng xóa danh mục con trước.");

            bool hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id && p.DeletedAt == null);
            if (hasProducts)
                throw new BadRequestException("Không thể xóa danh mục đang chứa sản phẩm.");

            category.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await ClearCategoryCachesAsync();

            return true;
        }

        public async Task<bool> RestoreCategoryAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt != null);
            if (category == null) throw new NotFoundException("Không tìm thấy danh mục trong thùng rác.");

            if (category.ParentId.HasValue)
            {
                var parent = await _context.Categories.FirstOrDefaultAsync(c => c.Id == category.ParentId);
                if (parent == null || parent.DeletedAt != null)
                    throw new BadRequestException("Danh mục cha của danh mục này đang nằm trong thùng rác. Vui lòng khôi phục danh mục cha trước.");
            }

            category.DeletedAt = null;
            await _context.SaveChangesAsync();

            await ClearCategoryCachesAsync();
            return true;
        }

        public async Task<List<CategoryResponse>> GetParentCategoriesAsync(string? searchQuery)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                var cachedData = await _cacheService.GetDataAsync<List<CategoryResponse>>(CACHE_KEY_PARENTS);
                if (cachedData != null) return cachedData;
            }

            var query = _context.Categories
                .Where(c => c.ParentId == null && c.DeletedAt == null)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(c => c.Name.Contains(searchQuery.Trim()));
            }

            var result = await query
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Image = c.Image,
                    ParentId = null,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                await _cacheService.SetDataAsync(CACHE_KEY_PARENTS, result, TimeSpan.FromHours(1));
            }

            return result;
        }

        public async Task<List<CategoryResponse>> GetChildCategoriesAsync(string? searchQuery)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                var cachedData = await _cacheService.GetDataAsync<List<CategoryResponse>>(CACHE_KEY_CHILDREN);
                if (cachedData != null) return cachedData;
            }

            var query = _context.Categories
                .Include(c => c.ParentCategory)
                .Where(c => c.ParentId != null && c.DeletedAt == null)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                query = query.Where(c => c.Name.Contains(searchQuery.Trim()));
            }

            var result = await query
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Image = c.Image,
                    ParentId = c.ParentId,
                    ParentName = c.ParentCategory != null ? c.ParentCategory.Name : null,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                await _cacheService.SetDataAsync(CACHE_KEY_CHILDREN, result, TimeSpan.FromHours(1));
            }

            return result;
        }

        public async Task<List<CategoryResponse>> GetCategoryTreeAsync()
        {
            var cachedTree = await _cacheService.GetDataAsync<List<CategoryResponse>>(CACHE_KEY_TREE);
            if (cachedTree != null)
            {
                return cachedTree;
            }

            var parentCategories = await _context.Categories
                .Where(c => c.ParentId == null && c.DeletedAt == null)
                .Include(c => c.SubCategories.Where(sub => sub.DeletedAt == null))
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            var result = parentCategories.Select(parent => new CategoryResponse
            {
                Id = parent.Id,
                Name = parent.Name,
                Slug = parent.Slug,
                Image = parent.Image,
                ParentId = null,
                CreatedAt = parent.CreatedAt,
                SubCategories = parent.SubCategories.Select(child => new CategoryResponse
                {
                    Id = child.Id,
                    Name = child.Name,
                    Slug = child.Slug,
                    Image = child.Image,
                    ParentId = child.ParentId,
                    ParentName = parent.Name,
                    CreatedAt = child.CreatedAt
                }).OrderBy(child => child.Name).ToList()
            }).ToList();

            await _cacheService.SetDataAsync(CACHE_KEY_TREE, result, TimeSpan.FromHours(2));

            return result;
        }
    }
}