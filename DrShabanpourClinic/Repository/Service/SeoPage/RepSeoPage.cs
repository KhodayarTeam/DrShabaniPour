using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.SeoPage;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.SeoPage
{
    public class RepSeoPage : ISeoPage
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepSeoPage(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Table_SeoPage>> GetAllAsync() =>
            await _context.Table_SeoPages.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.SeoPageID)
                .ToListAsync();

        public async Task<Table_SeoPage?> GetByIdAsync(long id) =>
            await _context.Table_SeoPages.AsNoTracking().FirstOrDefaultAsync(x => x.SeoPageID == id && !x.IsDelete);

        public async Task<SaveChangesResult.Result> SaveAsync(Table_SeoPage model)
        {
            var slug = ClsSecurity.NormalizeSlug(model.Slug);
            if (slug == null) return SaveChangesResult.Result.Error;

            if (!string.IsNullOrWhiteSpace(model.CanonicalOverride) && !ClsSecurity.IsSafeAbsoluteHttpUrl(model.CanonicalOverride))
                return SaveChangesResult.Result.Error;

            bool duplicate = await _context.Table_SeoPages.AnyAsync(x =>
                !x.IsDelete && x.Slug == slug && x.SeoPageID != model.SeoPageID);
            if (duplicate) return SaveChangesResult.Result.Duplicate;

            bool isEdit = model.SeoPageID > 0;
            Table_SeoPage entity;
            if (isEdit)
            {
                var found = await _context.Table_SeoPages.FirstOrDefaultAsync(x => x.SeoPageID == model.SeoPageID && !x.IsDelete);
                if (found == null) return SaveChangesResult.Result.NotFound;
                entity = found;
            }
            else
            {
                entity = new Table_SeoPage
                {
                    CreatedDate = DateTime.UtcNow
                };
                _context.Table_SeoPages.Add(entity);
            }

            entity.Slug = slug;
            entity.Title = model.Title.Trim();
            entity.MetaTitle = model.MetaTitle.Trim();
            entity.MetaDescription = model.MetaDescription.Trim();
            entity.Kicker = string.IsNullOrWhiteSpace(model.Kicker) ? "خدمات تخصصی" : model.Kicker.Trim();
            entity.H1Title = model.H1Title.Trim();
            entity.Summary = model.Summary?.Trim() ?? string.Empty;
            // Strict allowlist HTML sanitization (prevents stored XSS!)
            entity.ContentHtml = ClsHtmlSanitizer.Sanitize(model.ContentHtml);
            entity.CanonicalOverride = string.IsNullOrWhiteSpace(model.CanonicalOverride) ? null : model.CanonicalOverride.Trim();
            entity.ShowInFooter = model.ShowInFooter;
            entity.IsPublished = model.IsPublished;
            entity.SortOrder = model.SortOrder;
            entity.UpdatedDate = DateTime.UtcNow;
            entity.UpdatedByUserId = _clsUser.GetUserId(_httpContextAccessor);

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(isEdit ? AuditActionType.Update : AuditActionType.Create, nameof(Table_SeoPage), entity.SeoPageID.ToString(), $"{(isEdit ? "ویرایش" : "ایجاد")} صفحه تخصصی سئو: /{entity.Slug}");
                return SaveChangesResult.Result.Save;
            }
            catch (DbUpdateException) { return SaveChangesResult.Result.UpdateException; }
            catch { return SaveChangesResult.Result.Exception; }
        }

        public async Task<SaveChangesResult.Result> TogglePublishAsync(long id)
        {
            var entity = await _context.Table_SeoPages.FirstOrDefaultAsync(x => x.SeoPageID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsPublished = !entity.IsPublished;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.ToggleActive, nameof(Table_SeoPage), entity.SeoPageID.ToString(), $"تغییر وضعیت انتشار صفحه «/{entity.Slug}» به {(entity.IsPublished ? "منتشرشده" : "پیشنویس")}");
            return SaveChangesResult.Result.Save;
        }

        public async Task<SaveChangesResult.Result> DeleteAsync(long id)
        {
            var entity = await _context.Table_SeoPages.FirstOrDefaultAsync(x => x.SeoPageID == id && !x.IsDelete);
            if (entity == null) return SaveChangesResult.Result.NotFound;
            entity.IsDelete = true;
            entity.IsPublished = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.Delete, nameof(Table_SeoPage), entity.SeoPageID.ToString(), $"حذف صفحه تخصصی: /{entity.Slug}");
            return SaveChangesResult.Result.Save;
        }
    }
}
