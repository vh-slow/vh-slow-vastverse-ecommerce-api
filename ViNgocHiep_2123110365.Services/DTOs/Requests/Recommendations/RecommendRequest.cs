using System.ComponentModel.DataAnnotations;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Recommendations
{
    public class RecommendRequest
    {
        public List<int> RecentlyViewedProductIds { get; set; } = new List<int>();

        [Range(1, 50, ErrorMessage = "Số lượng sản phẩm yêu cầu không hợp lệ")]
        public int Limit { get; set; } = 12;
    }
}