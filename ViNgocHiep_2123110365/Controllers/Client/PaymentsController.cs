using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.API.Controllers.Client
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IVnPayService _vnPayService;
        private readonly IConfiguration _configuration;

        public PaymentsController(IVnPayService vnPayService, IConfiguration configuration)
        {
            _vnPayService = vnPayService;
            _configuration = configuration;
        }

        [HttpGet("vnpay-url/{orderId}")]
        [Authorize]
        public async Task<IActionResult> GetVnPayUrl(int orderId)
        {
            var url = await _vnPayService.CreatePaymentUrlAsync(orderId, HttpContext);
            return Ok(new { StatusCode = 200, Message = "Thành công", Data = url });
        }

        [HttpGet("vnpay-ipn")]
        [AllowAnonymous]
        public async Task<IActionResult> VnPayIpn()
        {
            var queryData = Request.Query;
            string jsonResponse = await _vnPayService.ProcessVnPayIpnWebhookAsync(queryData);
            return Content(jsonResponse, "application/json");
        }

        [HttpGet("vnpay-return")]
        [AllowAnonymous]
        public IActionResult PaymentReturn()
        {
            var responseCode = Request.Query["vnp_ResponseCode"].ToString();
            var orderId = Request.Query["vnp_TxnRef"].ToString();

            string frontendBaseUrl = _configuration["AppUrls:FrontendUrl"]
                                     ?? throw new System.Exception("Thiếu cấu hình AppUrls:FrontendUrl");

            if (responseCode == "00")
            {
                return Redirect($"{frontendBaseUrl}/checkout/success?orderId={orderId}");
            }
            else
            {
                return Redirect($"{frontendBaseUrl}/checkout/failed?orderId={orderId}");
            }
        }
    }
}