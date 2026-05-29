namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Orders
{
    public class AdminOrderDetailResponse : OrderDetailResponse
    {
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