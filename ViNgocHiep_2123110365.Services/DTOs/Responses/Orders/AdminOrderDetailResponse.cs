namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Orders
{
    public class AdminOrderDetailResponse : OrderResponse
    {
        public string ReceiverName { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;

        public OrderUserDto CustomerAccount { get; set; } = new OrderUserDto();
    }

    public class OrderUserDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string AccountStatus { get; set; } = string.Empty;
    }
}