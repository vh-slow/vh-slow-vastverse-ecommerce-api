namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Orders
{
    public class OrderDetailResponse : OrderResponse
    {
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string? TransactionCode { get; set; }

        public new List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        public List<OrderStatusHistoryResponse> StatusHistories { get; set; } = new List<OrderStatusHistoryResponse>();
    }

    public class OrderItemDto
    {
        public int ProductVariantId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal => Price * Quantity;
    }
}