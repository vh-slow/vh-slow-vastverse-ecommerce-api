using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Cart
{
    public class UpdateCartItemRequest
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm")]
        public int Quantity { get; set; }
    }
}