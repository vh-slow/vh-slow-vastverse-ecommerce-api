using System.ComponentModel.DataAnnotations;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Orders
{
    public class CheckoutRequest
    {
        [Required(ErrorMessage = "Tên người nhận không được để trống")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string ReceiverPhone { get; set; } = string.Empty;

        [Required] public string Province { get; set; } = string.Empty;
        [Required] public string District { get; set; } = string.Empty;
        [Required] public string Ward { get; set; } = string.Empty;
        [Required] public string StreetDetail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thiếu mã Quận/Huyện để tính phí vận chuyển")]
        public int ToDistrictId { get; set; }

        [Required(ErrorMessage = "Thiếu mã Phường/Xã để tính phí vận chuyển")]
        public string ToWardCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Giỏ hàng phải có ít nhất 1 sản phẩm")]
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }

    public class CartItemDto
    {
        [Required]
        public int ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int Quantity { get; set; }
    }
}