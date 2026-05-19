namespace ViNgocHiep_2123110365.Data.Entities
{
    public class ProductSpecValue
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SpecificationId { get; set; }
        public string Value { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public Product Product { get; set; } = null!;
        public Specification Specification { get; set; } = null!;
    }
}