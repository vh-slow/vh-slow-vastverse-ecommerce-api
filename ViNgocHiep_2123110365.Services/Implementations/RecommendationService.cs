using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Entities;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Recommendations;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Recommendations;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class RecommendationService : IRecommendationService
    {
        private readonly ApplicationDbContext _context;

        public RecommendationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RecordProductViewAsync(int productId, Guid? userId)
        {
            if (!userId.HasValue) return true;

            var productExists = await _context.Products.AnyAsync(p => p.Id == productId && p.DeletedAt == null);
            if (!productExists) return false;

            _context.ProductViews.Add(new ProductView
            {
                UserId = userId.Value,
                ProductId = productId,
                ViewedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProductRecommendResponse>> GetNewArrivalsAsync(int limit)
        {
            return await _context.Products
                .Where(p => p.DeletedAt == null && p.Status == 1)
                .OrderByDescending(p => p.CreatedAt)
                .Take(limit)
                .Select(p => new ProductRecommendResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    MinPrice = p.ProductVariants.Where(v => v.DeletedAt == null).Min(v => (decimal?)v.Price) ?? 0,
                    MainImage = p.ProductVariants.SelectMany(v => v.Product!.ProductImages).FirstOrDefault(img => img.IsMain)!.ImageUrl ?? "",
                    CategoryName = p.Category != null ? p.Category.Name : "Uncategorized",
                    TotalSales = p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity)
                })
                .ToListAsync();
        }

        public async Task<List<ProductRecommendResponse>> GetBestSellersAsync(int limit)
        {
            return await _context.Products
                .Where(p => p.DeletedAt == null && p.Status == 1)
                .OrderByDescending(p => p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity))
                .Take(limit)
                .Select(p => new ProductRecommendResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    MinPrice = p.ProductVariants.Where(v => v.DeletedAt == null).Min(v => (decimal?)v.Price) ?? 0,
                    MainImage = p.ProductVariants.SelectMany(v => v.Product!.ProductImages).FirstOrDefault(img => img.IsMain)!.ImageUrl ?? "",
                    CategoryName = p.Category != null ? p.Category.Name : "Uncategorized",
                    TotalSales = p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity)
                })
                .ToListAsync();
        }

        public async Task<List<ProductRecommendResponse>> GetJustForYouAsync(RecommendRequest request, Guid? userId)
        {
            var targetProductIds = new List<int>();

            if (userId.HasValue)
            {
                targetProductIds = await _context.ProductViews
                    .Where(pv => pv.UserId == userId.Value)
                    .OrderByDescending(pv => pv.ViewedAt)
                    .Select(pv => pv.ProductId)
                    .Distinct()
                    .Take(15)
                    .ToListAsync();
            }
            else if (request.RecentlyViewedProductIds != null && request.RecentlyViewedProductIds.Any())
            {
                targetProductIds = request.RecentlyViewedProductIds.Distinct().Take(15).ToList();
            }

            var recommendedProducts = new List<ProductRecommendResponse>();
            int remainingLimit = request.Limit;

            var baseQuery = _context.Products
                .Where(p => p.DeletedAt == null && p.Status == 1);

            if (targetProductIds.Any())
            {
                var preferredCategoryIds = await _context.Products
                    .Where(p => targetProductIds.Contains(p.Id))
                    .Select(p => p.CategoryId)
                    .Distinct()
                    .ToListAsync();

                var relatedProducts = await baseQuery
                    .Where(p => preferredCategoryIds.Contains(p.CategoryId) && !targetProductIds.Contains(p.Id))
                    .OrderByDescending(p => p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0)
                    .Take(remainingLimit)
                    .Select(p => new ProductRecommendResponse
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Slug = p.Slug,
                        MinPrice = p.ProductVariants.Where(v => v.DeletedAt == null).Min(v => (decimal?)v.Price) ?? 0,
                        MainImage = p.ProductImages.FirstOrDefault(img => img.IsMain) != null
                                    ? p.ProductImages.FirstOrDefault(img => img.IsMain)!.ImageUrl
                                    : "",
                        CategoryName = p.Category != null ? p.Category.Name : "Uncategorized",
                        TotalSales = p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity)
                    })
                    .ToListAsync();

                recommendedProducts.AddRange(relatedProducts);
                remainingLimit -= relatedProducts.Count;
            }

            if (remainingLimit > 0 && targetProductIds.Any())
            {
                var alreadyRecommendedIds = recommendedProducts.Select(r => r.Id).ToList();

                var viewedProducts = await baseQuery
                    .Where(p => targetProductIds.Contains(p.Id) && !alreadyRecommendedIds.Contains(p.Id))
                    .Take(remainingLimit)
                    .Select(p => new ProductRecommendResponse
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Slug = p.Slug,
                        MinPrice = p.ProductVariants.Where(v => v.DeletedAt == null).Min(v => (decimal?)v.Price) ?? 0,
                        MainImage = p.ProductImages.FirstOrDefault(img => img.IsMain) != null
                                    ? p.ProductImages.FirstOrDefault(img => img.IsMain)!.ImageUrl
                                    : "",
                        CategoryName = p.Category != null ? p.Category.Name : "Uncategorized",
                        TotalSales = p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity)
                    })
                    .ToListAsync();

                recommendedProducts.AddRange(viewedProducts);
                remainingLimit -= viewedProducts.Count;
            }

            if (remainingLimit > 0)
            {
                var alreadyRecommendedIds = recommendedProducts.Select(r => r.Id).ToList();

                var fillProducts = await baseQuery
                    .Where(p => !alreadyRecommendedIds.Contains(p.Id))
                    .OrderByDescending(p => p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0)
                    .Take(remainingLimit)
                    .Select(p => new ProductRecommendResponse
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Slug = p.Slug,
                        MinPrice = p.ProductVariants.Where(v => v.DeletedAt == null).Min(v => (decimal?)v.Price) ?? 0,
                        MainImage = p.ProductImages.FirstOrDefault(img => img.IsMain) != null
                                    ? p.ProductImages.FirstOrDefault(img => img.IsMain)!.ImageUrl
                                    : "",
                        CategoryName = p.Category != null ? p.Category.Name : "Uncategorized",
                        TotalSales = p.ProductVariants.SelectMany(v => v.OrderItems).Sum(oi => oi.Quantity)
                    })
                    .ToListAsync();

                recommendedProducts.AddRange(fillProducts);
            }

            return recommendedProducts;
        }
    }
}