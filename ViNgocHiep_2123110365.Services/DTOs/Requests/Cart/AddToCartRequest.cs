using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Cart
{
    public class AddToCartRequest
    {
        [Required]
        public int ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }
    }
}