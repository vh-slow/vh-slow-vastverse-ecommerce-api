namespace ViNgocHiep_2123110365.Data.Entities
{
    public class Cart
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}