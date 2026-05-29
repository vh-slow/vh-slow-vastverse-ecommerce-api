namespace ViNgocHiep_2123110365.Data.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductVariantId { get; set; }
        public int Quantity { get; set; }

        public decimal PriceSnapshot { get; set; }
        public string NameSnapshot { get; set; } = string.Empty;

        public string SkuSnapshot { get; set; } = string.Empty;
        public string ImageSnapshot { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public Order Order { get; set; } = null!;
        public ProductVariant ProductVariant { get; set; } = null!;
    }
}