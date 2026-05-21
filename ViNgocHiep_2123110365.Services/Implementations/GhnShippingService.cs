using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Shipping;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Shipping;
using ViNgocHiep_2123110365.Services.Exceptions;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class GhnShippingService : IShippingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWarehouseService _warehouseService;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public GhnShippingService(
            ApplicationDbContext context,
            IWarehouseService warehouseService,
            HttpClient httpClient,
            IConfiguration config)
        {
            _context = context;
            _warehouseService = warehouseService;
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<ShippingFeeResponse> CalculateFeeAsync(ShippingFeeRequest request)
        {
            var originWarehouse = await _warehouseService.GetActiveWarehouseAsync();
            if (originWarehouse == null)
                throw new BadRequestException("Hệ thống chưa cấu hình Kho xuất hàng.");

            var variantIds = request.Items.Select(i => i.ProductVariantId).ToList();
            var variantsInDb = await _context.ProductVariants
                .Where(v => variantIds.Contains(v.Id) && v.DeletedAt == null)
                .AsNoTracking()
                .ToListAsync();

            int totalWeightGrams = 0;
            int totalInsuranceValue = 0;

            foreach (var item in request.Items)
            {
                var dbVariant = variantsInDb.FirstOrDefault(v => v.Id == item.ProductVariantId);
                if (dbVariant != null)
                {
                    totalWeightGrams += dbVariant.Weight * item.Quantity;
                    totalInsuranceValue += (int)(dbVariant.Price * item.Quantity);
                }
            }

            if (totalWeightGrams == 0) totalWeightGrams = 500;

            var payload = new
            {
                service_type_id = 2,
                insurance_value = totalInsuranceValue > 5000000 ? 5000000 : totalInsuranceValue,
                from_district_id = originWarehouse.DistrictId,
                to_district_id = request.ToDistrictId,
                to_ward_code = request.ToWardCode,
                weight = totalWeightGrams
            };

            var apiUrl = _config["GhnSettings:ApiUrl"];
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Token", _config["GhnSettings:Token"]);
            _httpClient.DefaultRequestHeaders.Add("ShopId", _config["GhnSettings:ShopId"]);

            var response = await _httpClient.PostAsJsonAsync(apiUrl, payload);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Không thể tính phí vận chuyển từ đối tác lúc này.");
            }

            var responseStream = await response.Content.ReadAsStreamAsync();
            using var jsonDoc = await JsonDocument.ParseAsync(responseStream);

            decimal finalFee = jsonDoc.RootElement.GetProperty("data").GetProperty("total").GetDecimal();

            return new ShippingFeeResponse
            {
                TotalShippingFee = finalFee,
                ExpectedDeliveryTime = DateTime.UtcNow.AddDays(3).ToString("dd/MM/yyyy")
            };
        }
    }
}