using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Orders
{
    public class CheckoutSummaryRequest
    {
        [Required]
        [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm để thanh toán")]
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();

        [Required(ErrorMessage = "Thiếu mã Quận/Huyện để tính phí vận chuyển")]
        public int ToDistrictId { get; set; }

        [Required(ErrorMessage = "Thiếu mã Phường/Xã để tính phí vận chuyển")]
        public string ToWardCode { get; set; } = string.Empty;
    }
}