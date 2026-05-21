using ViNgocHiep_2123110365.Services.DTOs.Requests.AuditLogs;
using ViNgocHiep_2123110365.Services.DTOs.Responses.AuditLogs;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;

namespace ViNgocHiep_2123110365.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task<PagedResponse<AuditLogResponse>> GetAuditLogsAsync(AuditLogFilter filter);
    }
}