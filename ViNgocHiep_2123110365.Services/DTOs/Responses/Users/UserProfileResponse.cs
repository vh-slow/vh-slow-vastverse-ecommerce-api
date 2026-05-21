namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Users
{
    public class UserProfileResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Avatar { get; set; }

        public List<UserAddressResponse> Addresses { get; set; } = new List<UserAddressResponse>();
    }
}