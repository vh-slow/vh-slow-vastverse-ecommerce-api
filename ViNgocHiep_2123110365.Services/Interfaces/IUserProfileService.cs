using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Users;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IUserProfileService
    {
        Task<UserProfileResponse> GetMyProfileAsync(Guid userId);
        Task<bool> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);

        Task<List<UserAddressResponse>> GetMyAddressesAsync(Guid userId);
        Task<UserAddressResponse> GetAddressDetailAsync(Guid userId, int addressId);
        Task<UserAddressResponse> AddAddressAsync(Guid userId, UserAddressRequest request);
        Task<bool> UpdateAddressAsync(Guid userId, int addressId, UserAddressRequest request);
        Task<bool> DeleteAddressAsync(Guid userId, int addressId);
        Task<bool> SetDefaultAddressAsync(Guid userId, int addressId);
    }
}