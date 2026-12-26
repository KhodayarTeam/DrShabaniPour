using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.ServiceItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.ServiceItem
{
    public class RepServiceItem : IServiceItem
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepServiceItem(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_Service>> GetAllAsync() =>
            await _context.Table_Services.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ServiceID)
                .ToListAsync();

        public async Task<Table_Service?> GetByIdAsync(long id) =>
            await _context.Table_Services.AsNoTracking().FirstOrDefaultAsync(x => x.ServiceID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_Service model)
        {
            bool isEdit = model.ServiceID > 0;
            Table_Service entity;
            if (isEdit)
            {
                var found = await _context.Table_Services.FirstOrDefaultAsync(x => x.ServiceID == model.ServiceID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_Service
                {
                    RegisterDate = DateTime.UtcNow,
                    UserRegisterID = _clsUser.GetUserId(_httpContextAccessor),
                    IsDelete = false
                };
                _context.Table_Services.Add(entity);
            }

            entity.Title = model.Title.Trim();
            entity.Description = model.Description.Trim();
            entity.IconKey = string.IsNullOrWhiteSpace(model.IconKey) ? "thyroid" : model.IconKey.Trim();
            entity.TagsCsv = model.TagsCsv?.Trim() ?? string.Empty;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_Service), entity.ServiceID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} خدمت: {entity.Title}");
                return SaveChangesResult.Result.Save;
            }
            catch (DbUpdateException) { return SaveChangesResult.Result.UpdateException; }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> ToggleActiveAsync(long id)
        {
            var entity = await _context.Table_Services.FirstOrDefaultAsync(x => x.ServiceID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_Service), entity.ServiceID.ToString(), $"تغییر وضعیت نمایش خدمت «{entity.Title}» به {(entity.IsActive ? "فعال" : "غیرفعال")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_Services.FirstOrDefaultAsync(x => x.ServiceID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_Service), entity.ServiceID.ToString(), $"حذف خدمت: {entity.Title}");
            return SaveChangesResult.Result.Save;
        }
    }
}
