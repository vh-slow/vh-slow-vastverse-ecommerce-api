using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.StockIns
{
    public class CreateStockInRequest
    {
        [Required(ErrorMessage = "Vui lòng chọn Nhà cung cấp")]
        public int SupplierId { get; set; }

        public string? Note { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Phiếu nhập kho phải có ít nhất 1 sản phẩm")]
        public List<StockInItemRequest> Items { get; set; } = new List<StockInItemRequest>();
    }

    public class StockInItemRequest
    {
        [Required]
        public int ProductVariantId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập phải lớn hơn 0")]
        public int Quantity { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Giá gốc nhập vào không được âm")]
        public decimal ImportPrice { get; set; }
    }
}