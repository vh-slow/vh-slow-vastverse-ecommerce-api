using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Users
{
    public class UpdateProfileRequest
    {
        [Required(ErrorMessage = "Tên hiển thị không được để trống")]
        public string Name { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public IFormFile? AvatarFile { get; set; }
    }
}