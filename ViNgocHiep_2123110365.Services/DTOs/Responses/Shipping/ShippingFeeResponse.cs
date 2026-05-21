namespace ViNgocHiep_2123110365.Services.DTOs.Responses.Shipping
{
    public class ShippingFeeResponse
    {
        public decimal TotalShippingFee { get; set; }
        public string ExpectedDeliveryTime { get; set; } = string.Empty;
    }
}