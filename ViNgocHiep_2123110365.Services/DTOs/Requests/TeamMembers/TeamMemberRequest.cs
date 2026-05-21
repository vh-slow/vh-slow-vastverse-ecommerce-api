using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.TeamMembers
{
    public class TeamMemberRequest
    {
        [Required(ErrorMessage = "Tên thành viên không được để trống")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chức danh không được để trống")]
        public string Position { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public IFormFile? AvatarFile { get; set; }
    }
}