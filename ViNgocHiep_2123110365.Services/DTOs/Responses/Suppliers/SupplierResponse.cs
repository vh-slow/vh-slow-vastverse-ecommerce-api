namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Suppliers
{
    public class SupplierResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ContactName { get; set; }
        public string? LogoUrl { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? TaxCode { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}