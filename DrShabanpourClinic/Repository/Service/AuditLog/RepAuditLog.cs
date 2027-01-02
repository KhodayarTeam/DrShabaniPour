using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.ViewModel.Admin;
using DrShabanpourClinic.Repository.Interface.AuditLog;

namespace DrShabanpourClinic.Repository.Service.AuditLog
{
    public class RepAuditLog : IAuditLog
    {
        private readonly ClinicDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepAuditLog(ClinicDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(
            AuditActionType actionType,
            string entityName,
            string? entityId,
            string summary,
            bool isSuccess = true,
            string? overrideUserName = null,
            string? overrideUserId = null)
        {
            var log = new Table_AuditLog
            {
                UserId = overrideUserId ?? _clsUser.GetUserId(_httpContextAccessor),
                UserName = ClsSecurity.Truncate(overrideUserName ?? _clsUser.GetUserName(_httpContextAccessor), 120),
                ActionType = (int)actionType,
                EntityName = ClsSecurity.Truncate(entityName, 100),
                EntityId = ClsSecurity.Truncate(entityId, 100),
                Summary = ClsSecurity.Truncate(summary, 600),
                IpAddress = _clsUser.GetClientIp(_httpContextAccessor),
                UserAgent = _clsUser.GetUserAgent(_httpContextAccessor),
                IsSuccess = isSuccess,
                CreatedDate = DateTime.UtcNow
            };

            _context.Table_AuditLogs.Add(log);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Audit logging must not crash the main request if something transient happens.
            }
        }

        public async Task<AuditLogListViewModel> GetPagedAsync(string? search, int? actionType, bool? isSuccess, int page, int pageSize = 30)
        {
            if (page < 1) page = 1;
            if (pageSize < 10 || pageSize > 100) pageSize = 30;

            var query = _context.Table_AuditLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    x.UserName.Contains(term) ||
                    x.EntityName.Contains(term) ||
                    x.Summary.Contains(term) ||
                    (x.IpAddress != null && x.IpAddress.Contains(term)));
            }

            if (actionType.HasValue && actionType.Value > 0)
                query = query.Where(x => x.ActionType == actionType.Value);

            if (isSuccess.HasValue)
                query = query.Where(x => x.IsSuccess == isSuccess.Value);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new AuditLogListViewModel
            {
                Items = items,
                Search = search,
                ActionTypeFilter = actionType,
                SuccessFilter = isSuccess,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            };
        }

        public async Task<List<Table_AuditLog>> GetRecentAsync(int count = 10)
        {
            return await _context.Table_AuditLogs.AsNoTracking()
                .OrderByDescending(x => x.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> CountFailedLoginsSinceAsync(DateTime sinceUtc)
        {
            return await _context.Table_AuditLogs.AsNoTracking()
                .CountAsync(x =>
                    (x.ActionType == (int)AuditActionType.LoginFailed || x.ActionType == (int)AuditActionType.LoginLockedOut) &&
                    x.CreatedDate >= sinceUtc);
        }
    }
}
