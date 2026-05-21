using ViNgocHiep_2123110365.Services.DTOs.Requests.Base;

namespace ViNgocHiep_2123110365.Services.DTOs.Requests.AuditLogs
{
    public class AuditLogFilter : PaginationFilter
    {

        public string? Action { get; set; }
        public string? TableName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

    }
}