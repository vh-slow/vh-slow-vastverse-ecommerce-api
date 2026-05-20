using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Data.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int RoleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Phone { get; set; }

        public UserStatus Status { get; set; } = UserStatus.Active;

        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public Role Role { get; set; } = null!;
        public ICollection<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public Cart? Cart { get; set; }
    }
}