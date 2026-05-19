using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Products;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Products;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Helpers;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<ProductResponse>> GetProductsForClientAsync(ClientProductFilter filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .Include(p => p.ProductImages)
                .Where(p => p.DeletedAt == null && p.Status == 1)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                query = query.Where(p => p.Name.Contains(filter.SearchQuery));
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

            var totalRecords = await query.CountAsync();
            var products = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var responseData = MapToProductResponseList(products);
            return new PagedResponse<ProductResponse>(responseData, filter.PageNumber, filter.PageSize, totalRecords);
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
                MainImageUrl = p.ProductImages.FirstOrDefault(img => img.IsMain)?.ImageUrl,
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

        public async Task<ProductResponse> CreateProductAsync(ProductCreateRequest request, Guid currentUserId)
        {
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

        public async Task<ProductResponse> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants.Where(v => v.DeletedAt == null))
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);

            if (product == null) throw new NotFoundException("Product", id);

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                CategoryName = product.Category?.Name ?? "",
                MainImageUrl = product.ProductImages.FirstOrDefault(img => img.IsMain)?.ImageUrl,
                Status = product.Status,
                Variants = product.ProductVariants.Select(v => new VariantResponseDto
                {
                    Id = v.Id,
                    Sku = v.Sku,
                    VariantName = v.VariantName,
                    Price = v.Price,
                    StockQuantity = v.StockQuantity
                }).ToList()
            };
        }

        public async Task<bool> UpdateProductAsync(int id, ProductUpdateRequest request)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
            if (product == null) throw new NotFoundException("Product", id);

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId && c.DeletedAt == null);
            if (!categoryExists) throw new BadRequestException("Danh mục không tồn tại.");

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
            await _context.SaveChangesAsync();
            return true;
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
            }

            return uploadedUrls;
        }
    }
}