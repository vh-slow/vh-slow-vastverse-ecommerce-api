namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Dashboard
{
    public class DashboardSummaryResponse
    {
        public decimal? TotalRevenue { get; set; }
        public decimal RevenuePercentChange { get; set; }

        public int NewOrdersCount { get; set; }
        public decimal OrdersPercentChange { get; set; }

        public int NewCustomersCount { get; set; }
        public decimal CustomersPercentChange { get; set; }

        public int PendingOrdersCount { get; set; }
    }

    public class RevenueChartItemResponse
    {
        public string Date { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class OrderStatusChartItemResponse
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TopProductResponse
    {
        public int ProductVariantId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal? TotalRevenue { get; set; }
    }

    public class RecentActivityResponse
    {
        public List<LowStockItemDto> LowStockItems { get; set; } = new List<LowStockItemDto>();
        public List<RecentOrderDto> RecentOrders { get; set; } = new List<RecentOrderDto>();
    }

    public class LowStockItemDto
    {
        public int ProductVariantId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int CurrentStock { get; set; }
    }

    public class RecentOrderDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerAvatar { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
    }
}