using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Orders
{
    public class CheckoutSummaryRequest
    {
        [Required]
        [MinLength(1, ErrorMessage = "Vui lòng chọn ít nhất 1 sản phẩm để thanh toán")]
        public List<int> CartItemIds { get; set; } = new List<int>();
    }
}