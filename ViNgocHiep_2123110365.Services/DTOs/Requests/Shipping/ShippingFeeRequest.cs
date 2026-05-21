using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Shipping
{
    public class ShippingFeeRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn Quận/Huyện giao hàng.")]
        public int ToDistrictId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Phường/Xã giao hàng.")]
        public string ToWardCode { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Phải có ít nhất 1 sản phẩm để tính phí.")]
        public List<ShippingItemRequest> Items { get; set; } = new List<ShippingItemRequest>();
    }

    public class ShippingItemRequest
    {
        public int ProductVariantId { get; set; }
        public int Quantity { get; set; }
    }
}