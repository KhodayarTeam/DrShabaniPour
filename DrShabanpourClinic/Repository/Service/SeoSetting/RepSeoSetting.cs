using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.SeoSetting;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.SeoSetting
{
    public class RepSeoSetting : ISeoSetting
    {
        private readonly ClinicDbContext _context;
        private readonly ISiteCache _siteCache;
        private readonly IAuditLog _auditLog;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClsUser _clsUser = new();

        public RepSeoSetting(ClinicDbContext context, ISiteCache siteCache, IAuditLog auditLog, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _siteCache = siteCache;
            _auditLog = auditLog;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Table_SeoSetting> GetAsync()
        {
            return await _context.Table_SeoSettings.AsNoTracking()
                       .OrderBy(x => x.SeoSettingID)
                       .FirstOrDefaultAsync()
                   ?? new Table_SeoSetting();
        }

        public async Task<SaveChangesResult.Result> UpdateAsync(Table_SeoSetting model, string sameAsLines)
        {
            var entity = await _context.Table_SeoSettings.OrderBy(x => x.SeoSettingID).FirstOrDefaultAsync();
            if (entity == null) return SaveChangesResult.Result.NotFound;

            if (!ClsSecurity.IsSafeAbsoluteHttpUrl(model.CanonicalUrl))
                return SaveChangesResult.Result.Error;

            var sameAs = (sameAsLines ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(ClsSecurity.IsSafeAbsoluteHttpUrl)
                .Distinct()
                .ToList();

            entity.SiteTitle = model.SiteTitle.Trim();
            entity.MetaDescription = model.MetaDescription.Trim();
            entity.Author = model.Author?.Trim() ?? string.Empty;
            entity.RobotsMetaContent = model.RobotsMetaContent.Trim();
            entity.ThemeColor = string.IsNullOrWhiteSpace(model.ThemeColor) ? "#7B247C" : model.ThemeColor.Trim();
            entity.GeoPlacename = model.GeoPlacename?.Trim() ?? string.Empty;
            entity.CanonicalUrl = ClsSchemaBuilder.NormalizeBaseUrl(model.CanonicalUrl);

            entity.OgType = string.IsNullOrWhiteSpace(model.OgType) ? "website" : model.OgType.Trim();
            entity.OgLocale = string.IsNullOrWhiteSpace(model.OgLocale) ? "fa_IR" : model.OgLocale.Trim();
            entity.OgSiteName = model.OgSiteName?.Trim() ?? string.Empty;
            entity.OgTitle = model.OgTitle?.Trim() ?? string.Empty;
            entity.OgDescription = model.OgDescription?.Trim() ?? string.Empty;

            entity.TwitterCard = model.TwitterCard is "summary" or "summary_large_image" ? model.TwitterCard : "summary";
            entity.TwitterTitle = model.TwitterTitle?.Trim() ?? string.Empty;
            entity.TwitterDescription = model.TwitterDescription?.Trim() ?? string.Empty;
            entity.GoogleSiteVerification = string.IsNullOrWhiteSpace(model.GoogleSiteVerification) ? null : model.GoogleSiteVerification.Trim();

            entity.SchemaClinicName = model.SchemaClinicName?.Trim() ?? string.Empty;
            entity.SchemaAlternateName = model.SchemaAlternateName?.Trim() ?? string.Empty;
            entity.SchemaDescription = model.SchemaDescription?.Trim() ?? string.Empty;
            entity.SchemaMedicalSpecialtiesCsv = model.SchemaMedicalSpecialtiesCsv?.Trim() ?? string.Empty;
            entity.SchemaLatitude = model.SchemaLatitude;
            entity.SchemaLongitude = model.SchemaLongitude;
            entity.SchemaAreaServedCsv = model.SchemaAreaServedCsv?.Trim() ?? string.Empty;
            entity.SchemaOpeningTime = string.IsNullOrWhiteSpace(model.SchemaOpeningTime) ? null : model.SchemaOpeningTime.Trim();
            entity.SchemaClosingTime = string.IsNullOrWhiteSpace(model.SchemaClosingTime) ? null : model.SchemaClosingTime.Trim();
            entity.SchemaPostalCode = string.IsNullOrWhiteSpace(model.SchemaPostalCode) ? null : model.SchemaPostalCode.Trim();
            entity.SchemaPriceRange = string.IsNullOrWhiteSpace(model.SchemaPriceRange) ? null : model.SchemaPriceRange.Trim();
            entity.SchemaSameAsJson = JsonSerializer.Serialize(sameAs);
            entity.SchemaReservationName = model.SchemaReservationName?.Trim() ?? string.Empty;

            entity.RobotsTxtContent = model.RobotsTxtContent?.Trim() ?? "User-agent: *\nAllow: /\n";
            entity.SitemapChangeFreq = string.IsNullOrWhiteSpace(model.SitemapChangeFreq) ? "monthly" : model.SitemapChangeFreq.Trim();
            entity.SitemapPriority = string.IsNullOrWhiteSpace(model.SitemapPriority) ? "1.0" : model.SitemapPriority.Trim();

            entity.UpdatedDate = DateTime.UtcNow;
            entity.UpdatedByUserId = _clsUser.GetUserId(_httpContextAccessor);

            try
            {
                await _context.SaveChangesAsync();
                _siteCache.InvalidateAll();
                await _auditLog.LogAsync(AuditActionType.Update, nameof(Table_SeoSetting), entity.SeoSettingID.ToString(), "به‌روزرسانی تنظیمات سئو، متاتگ‌ها، Schema، robots.txt و sitemap.xml");
                return SaveChangesResult.Result.Save;
            }
            catch (DbUpdateException)
            {
                return SaveChangesResult.Result.UpdateException;
            }
            catch
            {
                return SaveChangesResult.Result.Exception;
            }
        }
    }
}
