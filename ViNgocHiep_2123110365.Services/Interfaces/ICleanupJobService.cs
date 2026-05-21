namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface ICleanupJobService
    {
        Task CleanExpiredOrdersAndOtpsAsync();
    }
}