using ViNgocHiep_2123110365.Data.Enums;
using ViNgocHiep_2123110365.Services.DTOs.Requests.Banners;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Banners;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IBannerService
    {
        Task<PagedResponse<BannerResponse>> GetBannersForAdminAsync(BannerFilter filter);
        Task<BannerResponse> GetBannerByIdAsync(int id);
        Task<BannerResponse> CreateBannerAsync(BannerRequest request);
        Task<bool> UpdateBannerAsync(int id, BannerRequest request);
        Task<bool> DeleteBannerAsync(int id);
        Task<bool> RestoreBannerAsync(int id);

        Task<List<BannerResponse>> GetActiveBannersForClientAsync(BannerPlacement placement);
    }
}