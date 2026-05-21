namespace ViNgocHiep_2123110365.Data.Entities
{
    public class StockIn
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public Guid UserId { get; set; }

        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }

        public Supplier? Supplier { get; set; }
        public User? User { get; set; }

        public ICollection<StockInDetail> StockInDetails { get; set; } = new List<StockInDetail>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}