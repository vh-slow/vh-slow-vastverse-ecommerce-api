namespace ViNgocHiep_2123110365.Data.Entities
{
    public class StockInDetail
    {
        public int Id { get; set; }
        public int StockInId { get; set; }
        public int ProductVariantId { get; set; }

        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }

        public StockIn? StockIn { get; set; }
        public ProductVariant? ProductVariant { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}