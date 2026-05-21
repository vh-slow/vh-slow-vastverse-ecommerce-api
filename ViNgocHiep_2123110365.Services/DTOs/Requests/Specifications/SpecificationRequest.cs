using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Specifications
{
    public class SpecificationRequest
    {
        [Required(ErrorMessage = "Tên thông số không được để trống")]
        public string Name { get; set; } = string.Empty;
    }
}