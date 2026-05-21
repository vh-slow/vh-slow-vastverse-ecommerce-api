using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Specifications
{
    public class ProductSpecRequest
    {
        [Required]
        public int SpecificationId { get; set; }

        [Required(ErrorMessage = "Giá trị thông số không được để trống")]
        public string Value { get; set; } = string.Empty;
    }
}