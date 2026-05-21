using Microsoft.AspNetCore.Http;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IVnPayService
    {
        Task<string> CreatePaymentUrlAsync(int orderId, HttpContext context);

        Task<string> ProcessVnPayIpnWebhookAsync(IQueryCollection queryData);
    }
}