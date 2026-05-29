using System.ComponentModel.DataAnnotations;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Users
{
    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required(ErrorMessage = "Phải phân quyền cho người dùng")]
        public int RoleId { get; set; }
    }

    public class AdminUpdateUserRequest
    {
        [Required(ErrorMessage = "Tên không được để trống")]
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }

    public class ChangeUserRoleRequest
    {
        [Required(ErrorMessage = "Vai trò không được để trống")]
        public int RoleId { get; set; }
    }

    public class ChangeUserStatusRequest
    {
        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public UserStatus Status { get; set; }
    }
}