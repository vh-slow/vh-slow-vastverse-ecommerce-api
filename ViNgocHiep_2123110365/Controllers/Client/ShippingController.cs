using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Shipping;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/shipping")]
    [ApiController]
    [Authorize]
    public class ClientShippingController : ControllerBase
    {
        private readonly IShippingService _shippingService;

        public ClientShippingController(IShippingService shippingService)
        {
            _shippingService = shippingService;
        }

        [HttpPost("calculate-fee")]
        public async Task<IActionResult> CalculateFee([FromBody] ShippingFeeRequest request)
        {
            var result = await _shippingService.CalculateFeeAsync(request);
            return Ok(new { StatusCode = 200, Message = "Tính phí vận chuyển thành công", Data = result });
        }
    }
}