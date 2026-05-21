namespace ViNgocHiep_2123110365.Data.Entities
{
    public class ProductView
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public User? User { get; set; }
        public Product? Product { get; set; }
    }
}