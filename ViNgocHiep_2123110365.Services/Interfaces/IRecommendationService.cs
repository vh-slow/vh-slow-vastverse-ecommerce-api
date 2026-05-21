using ViNgocHiep_2123110365.Services.DTOs.Requests.Recommendations;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Recommendations;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IRecommendationService
    {
        Task<bool> RecordProductViewAsync(int productId, Guid? userId);

        Task<List<ProductRecommendResponse>> GetNewArrivalsAsync(int limit);
        Task<List<ProductRecommendResponse>> GetBestSellersAsync(int limit);
        Task<List<ProductRecommendResponse>> GetJustForYouAsync(RecommendRequest request, Guid? userId);
    }
}