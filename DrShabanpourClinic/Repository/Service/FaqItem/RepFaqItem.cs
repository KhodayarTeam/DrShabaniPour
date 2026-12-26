using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.FaqItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.FaqItem
{
    public class RepFaqItem : IFaqItem
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepFaqItem(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_FaqItem>> GetAllAsync() =>
            await _context.Table_FaqItems.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.FaqItemID)
                .ToListAsync();

        public async Task<Table_FaqItem?> GetByIdAsync(long id) =>
            await _context.Table_FaqItems.AsNoTracking().FirstOrDefaultAsync(x => x.FaqItemID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_FaqItem model)
        {
            bool isEdit = model.FaqItemID > 0;
            Table_FaqItem entity;
            if (isEdit)
            {
                var found = await _context.Table_FaqItems.FirstOrDefaultAsync(x => x.FaqItemID == model.FaqItemID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_FaqItem
                {
                    RegisterDate = DateTime.UtcNow,
                    UserRegisterID = _clsUser.GetUserId(_httpContextAccessor)
                };
                _context.Table_FaqItems.Add(entity);
            }

            entity.Question = model.Question.Trim();
            entity.Answer = model.Answer.Trim();
            entity.ShowInSchema = model.ShowInSchema;
            entity.IsExpandedDefault = model.IsExpandedDefault;
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_FaqItem), entity.FaqItemID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} سوال متداول: {ClsSecurity.Truncate(entity.Question, 80)}");
                return SaveChangesResult.Result.Save;
            }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> ToggleActiveAsync(long id)
        {
            var entity = await _context.Table_FaqItems.FirstOrDefaultAsync(x => x.FaqItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_FaqItem), entity.FaqItemID.ToString(), $"تغییر وضعیت سوال متداول به {(entity.IsActive ? "فعال" : "غیرفعال")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_FaqItems.FirstOrDefaultAsync(x => x.FaqItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_FaqItem), entity.FaqItemID.ToString(), $"حذف سوال متداول: {ClsSecurity.Truncate(entity.Question, 80)}");
            return SaveChangesResult.Result.Save;
        }
    }
}
