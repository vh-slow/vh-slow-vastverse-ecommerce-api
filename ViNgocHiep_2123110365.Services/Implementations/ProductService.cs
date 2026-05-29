using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Products;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Specifications;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ICacheService _cacheService;

        private const string CACHE_KEY_PRODUCT_DETAIL_PREFIX = "ProductDetail_";
        private const string CACHE_KEY_ALL_PRODUCT_NAMES = "AllActiveProductNames";

        public ProductService(ApplicationDbContext context, IMemoryCache cache, ICacheService cacheService)
        {
            _context = context;
            _cache = cache;
            _cacheService = cacheService;
        }

        public async Task<ProductDetailResponse> GetProductDetailForClientAsync(string slug)
        {
            string cacheKey = $"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{slug}";

            var cachedProduct = await _cacheService.GetDataAsync<ProductDetailResponse>(cacheKey);
            if (cachedProduct != null)
            {
                return cachedProduct;
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .Include(p => p.ProductSpecValues).ThenInclude(psv => psv.Specification)
                .Where(p => p.Slug == slug && p.DeletedAt == null && p.Status == 1)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (product == null)
                throw new NotFoundException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");

            var result = new ProductDetailResponse
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                Description = product.Description,
                CategoryName = product.Category?.Name ?? "N/A",
                Images = product.ProductImages
                            .OrderByDescending(i => i.IsMain)
                            .Select(i => i.ImageUrl)
                            .Where(url => !string.IsNullOrEmpty(url))
                            .Cast<string>()
                            .ToList(),
                Variants = product.ProductVariants.Select(v => new VariantResponseDto
                {
                    Id = v.Id,
                    Sku = v.Sku,
                    VariantName = v.VariantName,
                    Price = v.Price,
                    StockQuantity = v.StockQuantity
                }).ToList(),
                Specifications = product.ProductSpecValues.Select(psv => new ProductSpecResponse
                {
                    SpecificationId = psv.SpecificationId,
                    SpecificationName = psv.Specification.Name,
                    Value = psv.Value
                }).ToList()
            };

            await _cacheService.SetDataAsync(cacheKey, result, TimeSpan.FromMinutes(60));

            return result;
        }

        public async Task<List<string>> GetSearchSuggestionsAsync(string searchQuery, int limit = 5)
        {
            if (string.IsNullOrWhiteSpace(searchQuery)) return new List<string>();

            var queryNormalized = StringHelper.RemoveDiacritics(searchQuery);

            if (!_cache.TryGetValue(CACHE_KEY_ALL_PRODUCT_NAMES, out List<string>? productNames))
            {
                productNames = await _context.Products
                    .Where(p => p.Status == 1 && p.DeletedAt == null)
                    .Select(p => p.Name)
                    .AsNoTracking()
                    .ToListAsync();

                _cache.Set(CACHE_KEY_ALL_PRODUCT_NAMES, productNames, TimeSpan.FromMinutes(30));
            }

            if (productNames == null || !productNames.Any()) return new List<string>();

            var suggestions = productNames
                .Select(name => new
                {
                    Name = name,
                    NormalizedName = StringHelper.RemoveDiacritics(name),
                })
                .Select(x => new
                {
                    x.Name,
                    Distance = x.NormalizedName.Contains(queryNormalized)
                               ? 0
                               : StringHelper.ComputeLevenshteinDistance(queryNormalized, x.NormalizedName)
                })
                .Where(x => x.Distance <= 4)
                .OrderBy(x => x.Distance)
                .ThenBy(x => x.Name.Length)
                .Select(x => x.Name)
                .Take(limit)
                .ToList();

            return suggestions;
        }

        public async Task<PagedResponse<ProductResponse>> GetProductsForClientAsync(ClientProductFilter filter, Guid? userId = null)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .Include(p => p.ProductImages)
                .Where(p => p.DeletedAt == null && p.Status == 1)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var exactMatchQuery = query.Where(p => p.Name.Contains(filter.SearchQuery));

                if (await exactMatchQuery.AnyAsync())
                {
                    query = exactMatchQuery;
                }
                else
                {
                    var suggestedNames = await GetSearchSuggestionsAsync(filter.SearchQuery, 10);
                    if (suggestedNames.Any())
                    {
                        query = query.Where(p => suggestedNames.Contains(p.Name));
                    }
                    else
                    {
                        query = query.Where(p => false);
                    }
                }
            }

            if (filter.CategorySlugs != null && filter.CategorySlugs.Any())
            {
                query = query.Where(p => p.Category != null && filter.CategorySlugs.Contains(p.Category.Slug));
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.ProductVariants.Any(v => v.Price >= filter.MinPrice.Value));
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.ProductVariants.Any(v => v.Price <= filter.MaxPrice.Value));
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "price_asc" => query.OrderBy(p => p.ProductVariants.Min(v => v.Price)),
                    "price_desc" => query.OrderByDescending(p => p.ProductVariants.Min(v => v.Price)),
                    "oldest" => query.OrderBy(p => p.CreatedAt),
                    "newest" => query.OrderByDescending(p => p.CreatedAt),
                    "best_selling" => query.OrderByDescending(p =>
                                p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0),
                    _ => query.OrderByDescending(p => p.CreatedAt)
                };
            }
            else
            {
                List<int> recentProductIds = new List<int>();

                if (userId.HasValue)
                {
                    recentProductIds = await _context.ProductViews
                        .Where(pv => pv.UserId == userId.Value)
                        .OrderByDescending(pv => pv.ViewedAt)
                        .Select(pv => pv.ProductId)
                        .Distinct()
                        .Take(20)
                        .ToListAsync();
                }

                if (recentProductIds.Any())
                {
                    query = query
                        .OrderByDescending(p => recentProductIds.Contains(p.Id) ? 1 : 0)
                        .ThenByDescending(p => p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0)
                        .ThenByDescending(p => p.CreatedAt);
                }
                else
                {
                    query = query
                        .OrderByDescending(p => p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0)
                        .ThenByDescending(p => p.CreatedAt);
                }
            }

            var totalRecords = await query.CountAsync();

            var products = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var responseData = MapToProductResponseList(products);
            return new PagedResponse<ProductResponse>(responseData, filter.PageNumber, filter.PageSize, totalRecords);
        }

        public async Task<PriceRangeResponse> GetProductPriceRangeAsync(ClientProductFilter filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .Where(p => p.DeletedAt == null && p.Status == 1)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                var exactMatchQuery = query.Where(p => p.Name.Contains(filter.SearchQuery));

                if (await exactMatchQuery.AnyAsync())
                {
                    query = exactMatchQuery;
                }
                else
                {
                    var suggestedNames = await GetSearchSuggestionsAsync(filter.SearchQuery, 10);
                    if (suggestedNames.Any())
                    {
                        query = query.Where(p => suggestedNames.Contains(p.Name));
                    }
                    else
                    {
                        query = query.Where(p => false);
                    }
                }
            }

            if (filter.CategorySlugs != null && filter.CategorySlugs.Any())
            {
                query = query.Where(p => p.Category != null && filter.CategorySlugs.Contains(p.Category.Slug));
            }

            var variantsQuery = query.SelectMany(p => p.ProductVariants.Where(v => v.DeletedAt == null));

            decimal minPrice = 0;
            decimal maxPrice = 0;

            if (await variantsQuery.AnyAsync())
            {
                minPrice = await variantsQuery.MinAsync(v => v.Price);
                maxPrice = await variantsQuery.MaxAsync(v => v.Price);
            }

            return new PriceRangeResponse
            {
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };
        }

        public async Task<PagedResponse<ProductResponse>> GetProductsForAdminAsync(AdminProductFilter filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .AsNoTracking();

            if (filter.IsDeleted.HasValue)
            {
                query = filter.IsDeleted.Value
                    ? query.Where(p => p.DeletedAt != null)
                    : query.Where(p => p.DeletedAt == null);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                query = query.Where(p => p.Name.Contains(filter.SearchQuery));
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(p => p.Status == filter.Status.Value);
            }

            var totalRecords = await query.CountAsync();
            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var responseData = MapToProductResponseList(products);
            return new PagedResponse<ProductResponse>(responseData, filter.PageNumber, filter.PageSize, totalRecords);
        }

        private List<ProductResponse> MapToProductResponseList(List<Product> products)
        {
            return products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Slug = p.Slug,
                CategoryName = p.Category?.Name ?? "N/A",
                MainImage = p.ProductImages.FirstOrDefault(img => img.IsMain)?.ImageUrl,
                Status = p.Status,
                Variants = p.ProductVariants.Select(v => new VariantResponseDto
                {
                    Id = v.Id,
                    Sku = v.Sku,
                    VariantName = v.VariantName,
                    Price = v.Price,
                    StockQuantity = v.StockQuantity
                }).ToList()
            }).ToList();
        }

        public async Task<ProductAdminDetailResponse> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null) throw new NotFoundException("Sản phẩm không tồn tại trong hệ thống.");

            return new ProductAdminDetailResponse
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Slug = product.Slug,
                Description = product.Description,
                Status = product.Status,
                Images = product.ProductImages.OrderByDescending(img => img.IsMain).Select(img => new ProductImageDto
                {
                    Id = img.Id,
                    ImageUrl = img.ImageUrl,
                    IsMain = img.IsMain
                }).ToList(),
                Variants = product.ProductVariants.Select(v => new VariantResponseDto
                {
                    Id = v.Id,
                    Sku = v.Sku,
                    VariantName = v.VariantName,
                    Price = v.Price,
                    StockQuantity = v.StockQuantity,
                    ImageUrl = v.ImageUrl
                }).ToList()
            };
        }

        public async Task<ProductResponse> CreateProductAsync(ProductCreateRequest request, Guid currentUserId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == currentUserId);
            if (!userExists)
            {
                throw new UnauthorizedException("Phiên đăng nhập không hợp lệ hoặc tài khoản không còn tồn tại. Vui lòng đăng nhập lại!");
            }
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && c.DeletedAt == null);
            if (!categoryExists)
                throw new NotFoundException("Category", request.CategoryId);

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                string baseSlug = StringHelper.GenerateSlug(request.Name);
                string finalSlug = baseSlug;
                int counter = 1;

                while (await _context.Products.AnyAsync(p => p.Slug == finalSlug))
                {
                    finalSlug = $"{baseSlug}-{counter}";
                    counter++;
                }

                var newProduct = new Product
                {
                    CategoryId = request.CategoryId,
                    Name = request.Name,
                    Slug = finalSlug,
                    Description = request.Description,
                    Status = request.Status,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(newProduct);
                await _context.SaveChangesAsync();

                foreach (var variantDto in request.Variants)
                {
                    if (await _context.ProductVariants.AnyAsync(v => v.Sku == variantDto.Sku && v.DeletedAt == null))
                        throw new BadRequestException($"Mã SKU '{variantDto.Sku}' đã tồn tại trong hệ thống.");

                    var newVariant = new ProductVariant
                    {
                        ProductId = newProduct.Id,
                        Sku = variantDto.Sku,
                        VariantName = variantDto.VariantName,
                        Price = variantDto.Price,
                        StockQuantity = variantDto.InitialStock,
                        ImageUrl = variantDto.ImageUrl,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.ProductVariants.Add(newVariant);
                    await _context.SaveChangesAsync();

                    if (variantDto.InitialStock > 0)
                    {
                        var inventoryLog = new InventoryTransaction
                        {
                            ProductVariantId = newVariant.Id,
                            TransactionType = TransactionType.In,
                            Quantity = variantDto.InitialStock,
                            Note = "Khởi tạo tồn kho ban đầu khi tạo sản phẩm",
                            CreatedBy = currentUserId,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.InventoryTransactions.Add(inventoryLog);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ProductResponse
                {
                    Id = newProduct.Id,
                    Name = newProduct.Name,
                    Slug = newProduct.Slug,
                    Status = newProduct.Status
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateRequest request)
        {
            var product = await _context.Products
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null) throw new NotFoundException("Product", id);

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && c.DeletedAt == null);
            if (!categoryExists) throw new BadRequestException("Danh mục không tồn tại.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                string oldSlug = product.Slug;
                if (product.Name != request.Name)
                {
                    string baseSlug = StringHelper.GenerateSlug(request.Name);
                    string finalSlug = baseSlug;
                    int counter = 1;
                    while (await _context.Products.AnyAsync(p => p.Slug == finalSlug && p.Id != id))
                    {
                        finalSlug = $"{baseSlug}-{counter}";
                        counter++;
                    }
                    product.Slug = finalSlug;
                }

                product.Name = request.Name;
                product.CategoryId = request.CategoryId;
                product.Description = request.Description;
                product.Status = request.Status;
                product.UpdatedAt = DateTime.UtcNow;

                _context.Products.Update(product);

                var existingVariants = product.ProductVariants.ToList();
                var incomingVariantIds = request.Variants.Where(v => v.Id > 0).Select(v => v.Id).ToList();

                var variantsToDelete = existingVariants.Where(ev => !incomingVariantIds.Contains(ev.Id)).ToList();
                foreach (var variant in variantsToDelete)
                {
                    variant.DeletedAt = DateTime.UtcNow;
                    _context.ProductVariants.Update(variant);
                }

                foreach (var reqVariant in request.Variants)
                {
                    if (reqVariant.Id == 0)
                    {
                        if (await _context.ProductVariants.AnyAsync(v => v.Sku == reqVariant.Sku && v.DeletedAt == null))
                            throw new BadRequestException($"Mã SKU '{reqVariant.Sku}' đã tồn tại trong hệ thống.");

                        var newVariant = new ProductVariant
                        {
                            ProductId = product.Id,
                            Sku = reqVariant.Sku,
                            VariantName = reqVariant.VariantName,
                            Price = reqVariant.Price,
                            StockQuantity = reqVariant.StockQuantity,
                            ImageUrl = reqVariant.ImageUrl,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.ProductVariants.Add(newVariant);
                    }
                    else
                    {
                        var variantToUpdate = existingVariants.FirstOrDefault(ev => ev.Id == reqVariant.Id);
                        if (variantToUpdate != null)
                        {
                            if (await _context.ProductVariants.AnyAsync(v => v.Sku == reqVariant.Sku && v.Id != reqVariant.Id && v.DeletedAt == null))
                                throw new BadRequestException($"Mã SKU '{reqVariant.Sku}' đã tồn tại cho một biến thể khác.");

                            variantToUpdate.Sku = reqVariant.Sku;
                            variantToUpdate.VariantName = reqVariant.VariantName;
                            variantToUpdate.Price = reqVariant.Price;
                            variantToUpdate.ImageUrl = reqVariant.ImageUrl;

                            variantToUpdate.StockQuantity = reqVariant.StockQuantity;
                            variantToUpdate.UpdatedAt = DateTime.UtcNow;

                            _context.ProductVariants.Update(variantToUpdate);
                        }
                    }
                }

                if (request.DeletedImageIds != null && request.DeletedImageIds.Any())
                {
                    var imagesToDelete = await _context.ProductImages
                        .Where(img => img.ProductId == id && request.DeletedImageIds.Contains(img.Id))
                        .ToListAsync();

                    if (imagesToDelete.Any())
                    {
                        foreach (var img in imagesToDelete) { FileHelper.DeleteFile(img.ImageUrl); }

                        _context.ProductImages.RemoveRange(imagesToDelete);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _cacheService.RemoveDataAsync($"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{oldSlug}");
                if (oldSlug != product.Slug)
                {
                    await _cacheService.RemoveDataAsync($"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{product.Slug}");
                }

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null) throw new NotFoundException("Product", id);

            product.DeletedAt = DateTime.UtcNow;

            foreach (var variant in product.ProductVariants)
            {
                variant.DeletedAt = DateTime.UtcNow;
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            await _cacheService.RemoveDataAsync($"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{product.Slug}");

            return true;
        }

        public async Task<List<string>> UploadProductImagesAsync(int productId, List<IFormFile> images)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId && p.DeletedAt == null);
            if (product == null) throw new NotFoundException("Product", productId);

            if (images == null || images.Count == 0) throw new BadRequestException("Không có file ảnh nào được tải lên.");

            var uploadedUrls = new List<string>();
            var productImagesToSave = new List<ProductImage>();

            bool hasMainImage = await _context.ProductImages.AnyAsync(pi => pi.ProductId == productId && pi.IsMain);

            foreach (var image in images)
            {
                string? imageUrl = await FileHelper.UploadFileAsync(image, "products");

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    uploadedUrls.Add(imageUrl);
                    productImagesToSave.Add(new ProductImage
                    {
                        ProductId = productId,
                        ImageUrl = imageUrl,
                        IsMain = !hasMainImage,
                        CreatedAt = DateTime.UtcNow
                    });
                    hasMainImage = true;
                }
            }

            if (productImagesToSave.Any())
            {
                _context.ProductImages.AddRange(productImagesToSave);
                await _context.SaveChangesAsync();

                await _cacheService.RemoveDataAsync($"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{product.Slug}");
            }

            return uploadedUrls;
        }
        public async Task<bool> RestoreProductAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt != null);

            if (product == null) throw new NotFoundException("Không tìm thấy sản phẩm trong thùng rác.");

            var isCategoryAlive = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId && c.DeletedAt == null);
            if (!isCategoryAlive)
                throw new BadRequestException("Danh mục chứa sản phẩm này đang nằm trong thùng rác. Vui lòng khôi phục danh mục trước.");

            product.DeletedAt = null;

            foreach (var variant in product.ProductVariants)
            {
                if (variant.DeletedAt != null)
                {
                    variant.DeletedAt = null;
                }
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            await _cacheService.RemoveDataAsync($"{CACHE_KEY_PRODUCT_DETAIL_PREFIX}{product.Slug}");

            return true;
        }
    }
}