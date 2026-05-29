namespace ViNgocHiep_2123110365.Services.DTOs.Requests.Dashboard
{
    public enum DashboardTimeRange
    {
        Today = 1,
        Last7Days = 2,
        Last30Days = 3,
        ThisMonth = 4,
        ThisYear = 5,
        AllTime = 6
    }

    public class DashboardFilter
    {
        public DashboardTimeRange TimeRange { get; set; } = DashboardTimeRange.ThisMonth;

        public DateTime? CustomFromDate { get; set; }
        public DateTime? CustomToDate { get; set; }
    }
}