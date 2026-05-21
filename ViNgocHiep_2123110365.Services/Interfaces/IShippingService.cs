using ViNgocHiep_2123110365.Services.DTOs.Requests.Shipping;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Shipping;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IShippingService
    {
        Task<ShippingFeeResponse> CalculateFeeAsync(ShippingFeeRequest request);
    }
}