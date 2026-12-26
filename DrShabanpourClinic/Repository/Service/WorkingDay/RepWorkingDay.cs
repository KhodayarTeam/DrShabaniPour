using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.SiteCache;
using DrShabanpourClinic.Repository.Interface.WorkingDay;

namespace DrShabanpourClinic.Repository.Service.WorkingDay
{
    public class RepWorkingDay : IWorkingDay
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepWorkingDay(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_WorkingDay>> GetAllAsync() =>
            await _context.Table_WorkingDays.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.WorkingDayID)
                .ToListAsync();

        public async Task<Table_WorkingDay?> GetByIdAsync(long id) =>
            await _context.Table_WorkingDays.AsNoTracking().FirstOrDefaultAsync(x => x.WorkingDayID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_WorkingDay model)
        {
            bool isEdit = model.WorkingDayID > 0;
            Table_WorkingDay entity;
            if (isEdit)
            {
                var found = await _context.Table_WorkingDays.FirstOrDefaultAsync(x => x.WorkingDayID == model.WorkingDayID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_WorkingDay
                {
                    RegisterDate = DateTime.UtcNow,
                    UserRegisterID = _clsUser.GetUserId(_httpContextAccessor)
                };
                _context.Table_WorkingDays.Add(entity);
            }

            entity.DayName = model.DayName.Trim();
            entity.ShiftText = model.ShiftText.Trim();
            entity.SchemaDayUri = string.IsNullOrWhiteSpace(model.SchemaDayUri) ? null : model.SchemaDayUri.Trim();
            entity.OpenTime = string.IsNullOrWhiteSpace(model.OpenTime) ? null : model.OpenTime.Trim();
            entity.CloseTime = string.IsNullOrWhiteSpace(model.CloseTime) ? null : model.CloseTime.Trim();
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_WorkingDay), entity.WorkingDayID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} روز کاری: {entity.DayName} ({entity.ShiftText})");
                return SaveChangesResult.Result.Save;
            }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> ToggleActiveAsync(long id)
        {
            var entity = await _context.Table_WorkingDays.FirstOrDefaultAsync(x => x.WorkingDayID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_WorkingDay), entity.WorkingDayID.ToString(), $"تغییر وضعیت روز کاری «{entity.DayName}» به {(entity.IsActive ? "فعال" : "غیرفعال")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_WorkingDays.FirstOrDefaultAsync(x => x.WorkingDayID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_WorkingDay), entity.WorkingDayID.ToString(), $"حذف روز کاری: {entity.DayName}");
            return SaveChangesResult.Result.Save;
        }
    }
}
