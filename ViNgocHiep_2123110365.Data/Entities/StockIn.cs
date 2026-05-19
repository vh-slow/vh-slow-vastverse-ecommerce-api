namespace ViNgocHiep_2123110365.Data.Entities
{
    public class StockIn
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Supplier Supplier { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}