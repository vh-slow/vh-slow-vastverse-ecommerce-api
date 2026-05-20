namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Orders
{
    public class CheckoutSummaryResponse
    {
        public List<OrderItemDto> SelectedItems { get; set; } = new List<OrderItemDto>();
        public decimal Subtotal { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal TotalAmount { get; set; }
    }
}