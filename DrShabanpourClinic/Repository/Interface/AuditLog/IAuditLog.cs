using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.ViewModel.Admin;

namespace DrShabanpourClinic.Repository.Interface.AuditLog
{
    public interface IAuditLog
    {
        Task LogAsync(AuditActionType actionType, string entityName, string? entityId, string summary, bool isSuccess = true, string? overrideUserName = null, string? overrideUserId = null);
        Task<AuditLogListViewModel> GetPagedAsync(string? search, int? actionType, bool? isSuccess, int page, int pageSize = 30);
        Task<List<Table_AuditLog>> GetRecentAsync(int count = 10);
        Task<int> CountFailedLoginsSinceAsync(DateTime sinceUtc);
    }
}
