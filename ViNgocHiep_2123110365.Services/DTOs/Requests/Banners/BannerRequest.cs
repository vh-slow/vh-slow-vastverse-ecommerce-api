using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Banners
{
    public class BannerRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn vị trí hiển thị banner")]
        public BannerPlacement Placement { get; set; }

        public int DisplayOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        public string? Subtitle { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }

        public string? ButtonText { get; set; }
        public string? LinkUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
        public IFormFile? VideoFile { get; set; }
    }
}