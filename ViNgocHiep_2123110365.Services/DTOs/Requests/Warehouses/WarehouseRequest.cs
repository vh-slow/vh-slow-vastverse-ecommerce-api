using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Warehouses
{
    public class WarehouseRequest
    {
        [Required(ErrorMessage = "Tên kho không được để trống")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên người liên hệ không được để trống")]
        public string ContactName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string ContactPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Địa chỉ chi tiết không được để trống")]
        public string AddressDetail { get; set; } = string.Empty;

        public int ProvinceId { get; set; }
        public int DistrictId { get; set; }
        public string WardCode { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}