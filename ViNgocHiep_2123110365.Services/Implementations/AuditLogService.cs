using Microsoft.EntityFrameworkCore;
using ViNgocHiep_2123110365.Data.Context;
using ViNgocHiep_2123110365.Services.DTOs.Requests.AuditLogs;
using ViNgocHiep_2123110365.Services.DTOs.Responses.AuditLogs;
using ViNgocHiep_2123110365.Services.DTOs.Responses.Base;
using ViNgocHiep_2123110365.Services.Interfaces;

namespace ViNgocHiep_2123110365.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly ApplicationDbContext _context;

        public AuditLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<AuditLogResponse>> GetAuditLogsAsync(AuditLogFilter filter)
        {
            var baseQuery = from a in _context.AuditLogs.AsNoTracking()
                            join u in _context.Users on a.UserId equals u.Id into userGroup
                            from user in userGroup.DefaultIfEmpty()
                            select new
                            {
                                Log = a,
                                UserName = a.UserId == Guid.Empty
                                           ? "[Hệ thống tự động]"
                                           : (user != null ? user.Name : "Unknown User"),
                                UserEmail = user != null ? user.Email : ""
                            };

            if (!string.IsNullOrEmpty(filter.Action))
            {
                string actionUpper = filter.Action.ToUpper();
                baseQuery = baseQuery.Where(x => x.Log.Action == actionUpper);
            }

            if (!string.IsNullOrEmpty(filter.TableName))
            {
                baseQuery = baseQuery.Where(x => x.Log.TableName == filter.TableName);
            }

            if (filter.FromDate.HasValue)
            {
                baseQuery = baseQuery.Where(x => x.Log.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                baseQuery = baseQuery.Where(x => x.Log.CreatedAt <= filter.ToDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string kw = filter.SearchQuery.Trim();
                baseQuery = baseQuery.Where(x =>
                    x.UserName.Contains(kw) ||
                    x.UserEmail.Contains(kw) ||
                    x.Log.RecordId.Contains(kw) ||
                    (x.Log.OldData != null && x.Log.OldData.Contains(kw)) ||
                    (x.Log.NewData != null && x.Log.NewData.Contains(kw))
                );
            }

            var totalRecords = await baseQuery.CountAsync();

            var logs = await baseQuery
                .OrderByDescending(x => x.Log.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(x => new AuditLogResponse
                {
                    Id = x.Log.Id,
                    UserId = x.Log.UserId,
                    UserName = x.UserName,
                    Action = x.Log.Action,
                    TableName = x.Log.TableName,
                    RecordId = x.Log.RecordId,
                    OldData = x.Log.OldData,
                    NewData = x.Log.NewData,
                    CreatedAt = x.Log.CreatedAt
                })
                .ToListAsync();

            return new PagedResponse<AuditLogResponse>(logs, filter.PageNumber, filter.PageSize, totalRecords);
        }
    }
}