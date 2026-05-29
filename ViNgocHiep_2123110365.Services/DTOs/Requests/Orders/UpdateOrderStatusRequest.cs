using System.ComponentModel.DataAnnotations;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Orders
{
    public class UpdateOrderStatusRequest
    {
        [Required(ErrorMessage = "Trạng thái mới không được để trống")]
        public OrderStatus NewStatus { get; set; }

        [Required(ErrorMessage = "Lý do/Ghi chú cập nhật không được để trống")]
        public string Note { get; set; } = string.Empty;
    }
}