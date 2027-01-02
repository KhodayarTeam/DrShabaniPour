using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.GuidanceItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.GuidanceItem
{
    public class RepGuidanceItem : IGuidanceItem
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepGuidanceItem(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_GuidanceItem>> GetAllAsync(int? groupType = null)
        {
            var q = _context.Table_GuidanceItems.AsNoTracking().Where(x => !x.IsDelete);
            if (groupType.HasValue && groupType.Value is 1 or 2)
                q = q.Where(x => x.GroupType == groupType.Value);
            return await q.OrderBy(x => x.GroupType).ThenBy(x => x.SortOrder).ThenBy(x => x.GuidanceItemID).ToListAsync();
        }

        public async Task<Table_GuidanceItem?> GetByIdAsync(long id) =>
            await _context.Table_GuidanceItems.AsNoTracking().FirstOrDefaultAsync(x => x.GuidanceItemID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_GuidanceItem model)
        {
            if (model.GroupType is not (1 or 2)) return SaveChangesResult.Result.Error;
            bool isEdit = model.GuidanceItemID > 0;
            Table_GuidanceItem entity;
            if (isEdit)
            {
                var found = await _context.Table_GuidanceItems.FirstOrDefaultAsync(x => x.GuidanceItemID == model.GuidanceItemID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_GuidanceItem
                {
                    RegisterDate = DateTime.UtcNow,
                    UserRegisterID = _clsUser.GetUserId(_httpContextAccessor)
                };
                _context.Table_GuidanceItems.Add(entity);
            }

            entity.GroupType = model.GroupType;
            entity.Text = model.Text.Trim();
            entity.MarkerText = string.IsNullOrWhiteSpace(model.MarkerText) ? "✓" : model.MarkerText.Trim();
            entity.SortOrder = model.SortOrder;
            entity.IsActive = model.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_GuidanceItem), entity.GuidanceItemID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} مورد راهنما: {ClsSecurity.Truncate(entity.Text, 80)}");
                return SaveChangesResult.Result.Save;
            }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> ToggleActiveAsync(long id)
        {
            var entity = await _context.Table_GuidanceItems.FirstOrDefaultAsync(x => x.GuidanceItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_GuidanceItem), entity.GuidanceItemID.ToString(), $"تغییر وضعیت مورد راهنما به {(entity.IsActive ? "فعال" : "غیرفعال")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> MoveOrderAsync(long id, bool moveUp)
        {
            var current = await _context.Table_GuidanceItems.FirstOrDefaultAsync(x => x.GuidanceItemID == id && !x.IsDelete);
            if (current == null) return SaveChangesResult.Result.NotFound;

            var items = await _context.Table_GuidanceItems
                .Where(x => !x.IsDelete && x.GroupType == current.GroupType)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.GuidanceItemID)
                .ToListAsync();

            var idx = items.FindIndex(x => x.GuidanceItemID == id);
            var targetIdx = moveUp ? idx - 1 : idx + 1;
            if (targetIdx < 0 || targetIdx >= items.Count) return SaveChangesResult.Result.Save;

            (items[idx], items[targetIdx]) = (items[targetIdx], items[idx]);
            for (int i = 0; i < items.Count; i++) items[i].SortOrder = i + 1;

            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Update, nameof(Table_GuidanceItem), id.ToString(), "جابه‌جایی ترتیب نمایش موارد راهنمای بیمار");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> UpdateOrdersAsync(Dictionary<long, int> orders)
        {
            if (orders == null || orders.Count == 0) return SaveChangesResult.Result.Error_IsNull;
            var items = await _context.Table_GuidanceItems.Where(x => !x.IsDelete).ToListAsync();
            foreach (var item in items)
            {
                if (orders.TryGetValue(item.GuidanceItemID, out var ord))
                    item.SortOrder = Math.Clamp(ord, 1, 9999);
            }
            foreach (var group in items.GroupBy(x => x.GroupType))
            {
                var ordered = group.OrderBy(x => x.SortOrder).ThenBy(x => x.GuidanceItemID).ToList();
                for (int i = 0; i < ordered.Count; i++) ordered[i].SortOrder = i + 1;
            }

            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Update, nameof(Table_GuidanceItem), null, "ذخیره ترتیب چینش موارد راهنمای بیمار");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_GuidanceItems.FirstOrDefaultAsync(x => x.GuidanceItemID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_GuidanceItem), entity.GuidanceItemID.ToString(), $"حذف مورد راهنما: {ClsSecurity.Truncate(entity.Text, 80)}");
            return SaveChangesResult.Result.Save;
        }
    }
}
