using ViNgocHiep_2123110365.Services.DTOs.Requests.Dashboard;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Dashboard;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryResponse> GetSummaryAsync(DashboardFilter filter, bool isAdmin);
        Task<List<RevenueChartItemResponse>> GetRevenueChartAsync(DashboardFilter filter, bool isAdmin);
        Task<List<OrderStatusChartItemResponse>> GetOrderStatusChartAsync(DashboardFilter filter);
        Task<List<TopProductResponse>> GetTopProductsAsync(DashboardFilter filter, int limit, bool isAdmin);
        Task<RecentActivityResponse> GetRecentActivitiesAsync();
    }
}