using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Categories
{
    public class CategoryRequest
    {
        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Slug không được để trống")]
        public string Slug { get; set; } = string.Empty;

        public int? ParentId { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}