using ViNgocHiep_2123110365.Services.DTOs.Requests.Users;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Users;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IUserManagementService
    {
        Task<PagedResponse<AdminUserResponse>> GetUsersAsync(AdminUserFilter filter);
        Task<AdminUserDetailResponse> GetUserDetailAsync(Guid id);
        Task<AdminUserResponse> CreateUserAsync(CreateUserRequest request);
        Task<bool> UpdateUserAsync(Guid id, AdminUpdateUserRequest request);
        Task<bool> ChangeUserStatusAsync(Guid id, ChangeUserStatusRequest request);
        Task<bool> ChangeUserRoleAsync(Guid id, ChangeUserRoleRequest request);
    }
}