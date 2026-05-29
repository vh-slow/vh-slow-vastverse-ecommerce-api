namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Users
{
    public class AdminUserResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminUserDetailResponse : AdminUserResponse
    {
        public string? Avatar { get; set; }

        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }

        public List<UserAddressResponse> Addresses { get; set; } = new List<UserAddressResponse>();
    }
}