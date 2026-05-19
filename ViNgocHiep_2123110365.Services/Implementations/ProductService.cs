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

        public async Task<PagedResponse<ProductResponse>> GetPagedProductsAsync(ProductFilter filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .Where(p => p.DeletedAt == null)
                .AsNoTracking();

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

            var responseData = products.Select(p => new ProductResponse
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

            return new PagedResponse<ProductResponse>(responseData, filter.PageNumber, filter.PageSize, totalRecords);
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
                    Status = 1,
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
    }
}