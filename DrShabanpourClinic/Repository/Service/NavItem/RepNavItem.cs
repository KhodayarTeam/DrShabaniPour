using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.NavItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.NavItem
{
    public class RepNavItem : INavItem
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepNavItem(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_NavItem>> GetAllAsync(int? location = null)
        {
            var q = _context.Table_NavItems.AsNoTracking().Where(x => !x.IsDelete);
            if (location.HasValue && location.Value is 1 or 2 or 3)
                q = q.Where(x => x.Location == location.Value);
            return await q.OrderBy(x => x.Location).ThenBy(x => x.SortOrder).ThenBy(x => x.NavItemID).ToListAsync();
        }

        public async Task<Table_NavItem?> GetByIdAsync(long id) =>
            await _context.Table_NavItems.AsNoTracking().FirstOrDefaultAsync(x => x.NavItemID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_NavItem model)
        {
            if (model.Location is not (1 or 2 or 3)) return SaveChangesResult.Result.Error;
            if (!ClsSecurity.IsSafeUrl(model.Url)) return SaveChangesResult.Result.Error;

            bool isEdit = model.NavItemID > 0;
            Table_NavItem entity;
            if (isEdit)
            {
                var found = await _context.Table_NavItems.FirstOrDefaultAsync(x => x.NavItemID == model.NavItemID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_NavItem
                {
                    RegisterDate = DateTime.UtcNow,
                    UserRegisterID = _clsUser.GetUserId(_httpContextAccessor)
                };
                _context.Table_NavItems.Add(entity);
            }

            entity.Location = model.Location;
            entity.Title = model.Title.Trim();
            entity.Url = model.Url.Trim();
            entity.OpenInNewTab = model.OpenInNewTab;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_NavItem), entity.NavItemID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} لینک منو: {entity.Title}");
                return SaveChangesResult.Result.Save;
            }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> ToggleActiveAsync(long id)
        {
            var entity = await _context.Table_NavItems.FirstOrDefaultAsync(x => x.NavItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_NavItem), entity.NavItemID.ToString(), $"تغییر وضعیت لینک منو «{entity.Title}» به {(entity.IsActive ? "فعال" : "غیرفعال")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_NavItems.FirstOrDefaultAsync(x => x.NavItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_NavItem), entity.NavItemID.ToString(), $"حذف لینک منو: {entity.Title}");
            return SaveChangesResult.Result.Save;
        }
    }
}
