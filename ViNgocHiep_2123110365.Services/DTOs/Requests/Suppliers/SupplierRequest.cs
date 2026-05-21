using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Suppliers
{
    public class SupplierRequest
    {
        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        public string Name { get; set; } = string.Empty;

        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? TaxCode { get; set; }

        public int Status { get; set; } = 1;

        public IFormFile? LogoFile { get; set; }
    }
}