using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Dashboard;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Dashboard;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        private (DateTime? FromDate, DateTime? ToDate) GetDateRange(DashboardFilter filter)
        {
            if (filter.CustomFromDate.HasValue && filter.CustomToDate.HasValue)
                return (filter.CustomFromDate.Value, filter.CustomToDate.Value);

            DateTime now = DateTime.UtcNow;
            DateTime today = now.Date;

            return filter.TimeRange switch
            {
                DashboardTimeRange.Today => (today, now),
                DashboardTimeRange.Last7Days => (today.AddDays(-7), now),
                DashboardTimeRange.Last30Days => (today.AddDays(-30), now),
                DashboardTimeRange.ThisMonth => (new DateTime(today.Year, today.Month, 1), now),
                DashboardTimeRange.ThisYear => (new DateTime(today.Year, 1, 1), now),
                DashboardTimeRange.AllTime => (null, null),
                _ => (new DateTime(today.Year, today.Month, 1), now)
            };
        }

        private (DateTime? FromDate, DateTime? ToDate) GetPreviousDateRange(DashboardFilter filter)
        {
            DateTime now = DateTime.UtcNow;
            DateTime today = now.Date;

            return filter.TimeRange switch
            {
                DashboardTimeRange.Today => (today.AddDays(-1), today),
                DashboardTimeRange.Last7Days => (today.AddDays(-14), today.AddDays(-7)),
                DashboardTimeRange.Last30Days => (today.AddDays(-60), today.AddDays(-30)),
                DashboardTimeRange.ThisMonth => (new DateTime(today.Year, today.Month, 1).AddMonths(-1), new DateTime(today.Year, today.Month, 1)),
                DashboardTimeRange.ThisYear => (new DateTime(today.Year - 1, 1, 1), new DateTime(today.Year, 1, 1)),
                _ => (null, null)
            };
        }

        private decimal CalculatePercentChange(decimal current, decimal previous)
        {
            if (previous == 0) return current > 0 ? 100 : 0;
            return Math.Round(((current - previous) / previous) * 100, 2);
        }

        public async Task<DashboardSummaryResponse> GetSummaryAsync(DashboardFilter filter, bool isAdmin)
        {
            var (fromDate, toDate) = GetDateRange(filter);

            var orderQuery = _context.Orders.AsNoTracking();
            var userQuery = _context.Users.Where(u => u.RoleId == 2 && u.DeletedAt == null).AsNoTracking();

            if (fromDate.HasValue)
            {
                orderQuery = orderQuery.Where(o => o.CreatedAt >= fromDate.Value);
                userQuery = userQuery.Where(u => u.CreatedAt >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                orderQuery = orderQuery.Where(o => o.CreatedAt <= toDate.Value);
                userQuery = userQuery.Where(u => u.CreatedAt <= toDate.Value);
            }

            decimal currentRevenue = isAdmin ? await orderQuery.Where(o => o.Status == OrderStatus.Delivered).SumAsync(o => o.TotalAmount) : 0;
            int currentOrders = await orderQuery.CountAsync();
            int currentCustomers = await userQuery.CountAsync();

            int pendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);

            var (prevFrom, prevTo) = GetPreviousDateRange(filter);

            var prevOrderQuery = _context.Orders.AsNoTracking();
            var prevUserQuery = _context.Users.Where(u => u.RoleId == 2 && u.DeletedAt == null).AsNoTracking();

            if (prevFrom.HasValue && prevTo.HasValue)
            {
                prevOrderQuery = prevOrderQuery.Where(o => o.CreatedAt >= prevFrom.Value && o.CreatedAt < prevTo.Value);
                prevUserQuery = prevUserQuery.Where(u => u.CreatedAt >= prevFrom.Value && u.CreatedAt < prevTo.Value);
            }

            decimal prevRevenue = isAdmin ? await prevOrderQuery.Where(o => o.Status == OrderStatus.Delivered).SumAsync(o => o.TotalAmount) : 0;
            int prevOrders = await prevOrderQuery.CountAsync();
            int prevCustomers = await prevUserQuery.CountAsync();

            return new DashboardSummaryResponse
            {
                TotalRevenue = isAdmin ? currentRevenue : null,
                RevenuePercentChange = isAdmin ? CalculatePercentChange(currentRevenue, prevRevenue) : 0,

                NewOrdersCount = currentOrders,
                OrdersPercentChange = CalculatePercentChange(currentOrders, prevOrders),

                NewCustomersCount = currentCustomers,
                CustomersPercentChange = CalculatePercentChange(currentCustomers, prevCustomers),

                PendingOrdersCount = pendingOrders
            };
        }

        public async Task<List<RevenueChartItemResponse>> GetRevenueChartAsync(DashboardFilter filter, bool isAdmin)
        {
            if (!isAdmin) return new List<RevenueChartItemResponse>();

            var (fromDate, toDate) = GetDateRange(filter);
            var query = _context.Orders.AsNoTracking()
                .Where(o => o.Status == OrderStatus.Delivered);

            if (fromDate.HasValue) query = query.Where(o => o.CreatedAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(o => o.CreatedAt <= toDate.Value);

            var groupedData = await query
                .GroupBy(o => o.CreatedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return groupedData.Select(x => new RevenueChartItemResponse
            {
                Date = x.Date.ToString("dd/MM/yyyy"),
                Revenue = x.Revenue,
                OrderCount = x.OrderCount
            }).ToList();
        }

        public async Task<List<OrderStatusChartItemResponse>> GetOrderStatusChartAsync(DashboardFilter filter)
        {
            var (fromDate, toDate) = GetDateRange(filter);
            var query = _context.Orders.AsNoTracking();

            if (fromDate.HasValue) query = query.Where(o => o.CreatedAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(o => o.CreatedAt <= toDate.Value);

            var groupedData = await query
                .GroupBy(o => o.Status)
                .Select(g => new OrderStatusChartItemResponse
                {
                    Status = g.Key.ToString(),
                    Count = g.Count()
                })
                .ToListAsync();

            return groupedData;
        }

        public async Task<List<TopProductResponse>> GetTopProductsAsync(DashboardFilter filter, int limit, bool isAdmin)
        {
            var (fromDate, toDate) = GetDateRange(filter);

            var query = _context.OrderItems
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status != OrderStatus.Canceled && oi.Order.Status != OrderStatus.PaymentFailed)
                .AsNoTracking();

            if (fromDate.HasValue) query = query.Where(oi => oi.Order.CreatedAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(oi => oi.Order.CreatedAt <= toDate.Value);

            var topProducts = await query
                .GroupBy(oi => new { oi.ProductVariantId, oi.SkuSnapshot, oi.NameSnapshot, oi.ImageSnapshot })
                .Select(g => new TopProductResponse
                {
                    ProductVariantId = g.Key.ProductVariantId,
                    Sku = g.Key.SkuSnapshot,
                    ProductName = g.Key.NameSnapshot,
                    ImageUrl = g.Key.ImageSnapshot,
                    TotalQuantitySold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = isAdmin ? g.Sum(oi => oi.Quantity * oi.PriceSnapshot) : (decimal?)null
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(limit)
                .ToListAsync();

            return topProducts;
        }

        public async Task<RecentActivityResponse> GetRecentActivitiesAsync()
        {
            var lowStock = await _context.ProductVariants
                .Include(v => v.Product)
                .Include(v => v.Product!.ProductImages)
                .Where(v => v.DeletedAt == null && v.StockQuantity < 10)
                .OrderBy(v => v.StockQuantity)
                .Take(5)
                .Select(v => new LowStockItemDto
                {
                    ProductVariantId = v.Id,
                    Sku = v.Sku,
                    ProductName = $"{v.Product!.Name} - {v.VariantName}",
                    ImageUrl = !string.IsNullOrEmpty(v.ImageUrl)
                                ? v.ImageUrl
                                : v.Product!.ProductImages.FirstOrDefault(p => p.IsMain) != null
                                    ? v.Product.ProductImages.FirstOrDefault(p => p.IsMain)!.ImageUrl
                                    : string.Empty,
                    CurrentStock = v.StockQuantity
                })
                .ToListAsync();

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .Select(o => new RecentOrderDto
                {
                    OrderId = o.Id,
                    OrderCode = o.OrderCode,
                    Status = o.Status.ToString(),

                    CustomerName = o.User.Name,
                    CustomerAvatar = o.User.Avatar,
                    CustomerEmail = o.User.Email,

                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return new RecentActivityResponse
            {
                LowStockItems = lowStock,
                RecentOrders = recentOrders
            };
        }
    }
}