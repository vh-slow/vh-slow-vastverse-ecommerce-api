namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Inventory
{
    public class InventoryTransactionResponse
    {
        public int Id { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public int? ReferenceId { get; set; }

        public string? Note { get; set; }

        public string CreatorName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}