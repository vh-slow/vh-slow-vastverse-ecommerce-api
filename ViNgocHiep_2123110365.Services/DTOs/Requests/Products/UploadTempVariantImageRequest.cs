using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Products
{
    public class UploadTempVariantImageRequest
    {
        [Required(ErrorMessage = "File ảnh không được để trống.")]
        public IFormFile File { get; set; } = null!;

        [Required(ErrorMessage = "TempId không được để trống.")]
        public string TempId { get; set; } = string.Empty;
    }
}