namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Orders
{
    public class OrderStatusHistoryResponse
    {
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public string? Note { get; set; }
        public string ChangedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}