using System.Text;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.Context;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.PublicModel;
using DrShabanpourClinic.Repository.Interface.PublicSite;
using DrShabanpourClinic.Repository.Interface.SiteCache;

namespace DrShabanpourClinic.Repository.Service.PublicSite
{
    public class RepPublicSite : IPublicSite
    {
        private readonly ClinicDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ISiteCache _siteCache;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

        public RepPublicSite(ClinicDbContext context, IMemoryCache cache, ISiteCache siteCache)
        {
            _context = context;
            _cache = cache;
            _siteCache = siteCache;
        }

        public async Task<HomePagePublicModel> GetHomePageAsync()
        {
            var key = $"home_v{_siteCache.Version}";
            if (_cache.TryGetValue(key, out HomePagePublicModel? cached) && cached != null)
                return cached;

            var site = await _context.Table_SiteSettings.AsNoTracking().OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync()
                       ?? new Table_SiteSetting();
            var seo = await _context.Table_SeoSettings.AsNoTracking().OrderBy(x => x.SeoSettingID).FirstOrDefaultAsync()
                      ?? new Table_SeoSetting();

            var navItems = await _context.Table_NavItems.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.NavItemID)
                .ToListAsync();

            var services = await _context.Table_Services.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ServiceID)
                .ToListAsync();

            var guidance = await _context.Table_GuidanceItems.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.GuidanceItemID)
                .ToListAsync();

            var workingDays = await _context.Table_WorkingDays.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.WorkingDayID)
                .ToListAsync();

            var faqs = await _context.Table_FaqItems.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.FaqItemID)
                .ToListAsync();

            var footerSeoPages = site.ShowSeoPagesInFooter
                ? await _context.Table_SeoPages.AsNoTracking()
                    .Where(x => x.IsPublished && x.ShowInFooter && !x.IsDelete)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.SeoPageID)
                    .ToListAsync()
                : new List<Table_SeoPage>();

            var baseUrl = ClsSchemaBuilder.NormalizeBaseUrl(seo.CanonicalUrl);
            var model = new HomePagePublicModel
            {
                Site = site,
                Seo = seo,
                HeaderNavItems = navItems.Where(x => x.Location == (int)NavLocation.HeaderDesktop).ToList(),
                MobileNavItems = navItems.Where(x => x.Location == (int)NavLocation.MobileDrawer).ToList(),
                FooterNavItems = navItems.Where(x => x.Location == (int)NavLocation.Footer).ToList(),
                Services = services,
                Symptoms = guidance.Where(x => x.GroupType == (int)GuidanceGroupType.Symptom).ToList(),
                PreVisitTips = guidance.Where(x => x.GroupType == (int)GuidanceGroupType.PreVisitTip).ToList(),
                WorkingDays = workingDays,
                Faqs = faqs,
                FooterSeoPages = footerSeoPages,
                AbsoluteBaseUrl = baseUrl,
                AbsoluteOgImageUrl = ClsSchemaBuilder.ToAbsoluteUrl(baseUrl, site.OgImagePath),
                SchemaJsonLd = ClsSchemaBuilder.BuildHomeJsonLd(site, seo, workingDays, faqs)
            };

            _cache.Set(key, model, CacheDuration);
            return model;
        }

        public async Task<SeoPagePublicModel?> GetSeoPageAsync(string slug)
        {
            if (!ClsSecurity.IsValidSlug(slug)) return null;

            var key = $"seopage_{slug.ToLowerInvariant()}_v{_siteCache.Version}";
            if (_cache.TryGetValue(key, out SeoPagePublicModel? cached))
                return cached;

            var page = await _context.Table_SeoPages.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Slug == slug.ToLowerInvariant() && x.IsPublished && !x.IsDelete);

            if (page == null) return null;

            var site = await _context.Table_SiteSettings.AsNoTracking().OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync()
                       ?? new Table_SiteSetting();
            var seo = await _context.Table_SeoSettings.AsNoTracking().OrderBy(x => x.SeoSettingID).FirstOrDefaultAsync()
                      ?? new Table_SeoSetting();

            var navItems = await _context.Table_NavItems.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.NavItemID)
                .ToListAsync();

            var related = await _context.Table_SeoPages.AsNoTracking()
                .Where(x => x.IsPublished && !x.IsDelete && x.SeoPageID != page.SeoPageID)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.SeoPageID)
                .Take(6)
                .ToListAsync();

            var baseUrl = ClsSchemaBuilder.NormalizeBaseUrl(seo.CanonicalUrl);
            var canonical = !string.IsNullOrWhiteSpace(page.CanonicalOverride) && ClsSecurity.IsSafeAbsoluteHttpUrl(page.CanonicalOverride)
                ? page.CanonicalOverride.Trim()
                : $"{baseUrl}{page.Slug}";

            var model = new SeoPagePublicModel
            {
                Site = site,
                Seo = seo,
                Page = page,
                HeaderNavItems = navItems.Where(x => x.Location == (int)NavLocation.HeaderDesktop).ToList(),
                MobileNavItems = navItems.Where(x => x.Location == (int)NavLocation.MobileDrawer).ToList(),
                FooterNavItems = navItems.Where(x => x.Location == (int)NavLocation.Footer).ToList(),
                RelatedPages = related,
                CanonicalUrl = canonical,
                AbsoluteOgImageUrl = ClsSchemaBuilder.ToAbsoluteUrl(baseUrl, site.OgImagePath),
                SchemaJsonLd = ClsSchemaBuilder.BuildSeoPageJsonLd(site, seo, page)
            };

            _cache.Set(key, model, CacheDuration);
            return model;
        }

        public async Task<string> GetRobotsTxtAsync()
        {
            var key = $"robots_v{_siteCache.Version}";
            if (_cache.TryGetValue(key, out string? cached) && cached != null)
                return cached;

            var seo = await _context.Table_SeoSettings.AsNoTracking().OrderBy(x => x.SeoSettingID).FirstOrDefaultAsync()
                      ?? new Table_SeoSetting();
            var baseUrl = ClsSchemaBuilder.NormalizeBaseUrl(seo.CanonicalUrl);
            var content = ClsSecurity.NormalizeRobotsTxt(seo.RobotsTxtContent, $"{baseUrl}sitemap.xml");

            _cache.Set(key, content, CacheDuration);
            return content;
        }

        public async Task<string> GetSitemapXmlAsync()
        {
            var key = $"sitemap_v{_siteCache.Version}";
            if (_cache.TryGetValue(key, out string? cached) && cached != null)
                return cached;

            var site = await _context.Table_SiteSettings.AsNoTracking().OrderBy(x => x.SiteSettingID).FirstOrDefaultAsync();
            var seo = await _context.Table_SeoSettings.AsNoTracking().OrderBy(x => x.SeoSettingID).FirstOrDefaultAsync()
                      ?? new Table_SeoSetting();
            var publishedPages = await _context.Table_SeoPages.AsNoTracking()
                .Where(x => x.IsPublished && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.SeoPageID)
                .ToListAsync();

            var baseUrl = ClsSchemaBuilder.NormalizeBaseUrl(seo.CanonicalUrl);
            var homeLastMod = new[] { seo.UpdatedDate, site?.UpdatedDate ?? seo.UpdatedDate }.Max().ToString("yyyy-MM-dd");

            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            var urlset = new XElement(ns + "urlset",
                new XElement(ns + "url",
                    new XElement(ns + "loc", baseUrl),
                    new XElement(ns + "lastmod", homeLastMod),
                    new XElement(ns + "changefreq", string.IsNullOrWhiteSpace(seo.SitemapChangeFreq) ? "monthly" : seo.SitemapChangeFreq),
                    new XElement(ns + "priority", string.IsNullOrWhiteSpace(seo.SitemapPriority) ? "1.0" : seo.SitemapPriority)
                )
            );

            foreach (var p in publishedPages)
            {
                var loc = !string.IsNullOrWhiteSpace(p.CanonicalOverride) && ClsSecurity.IsSafeAbsoluteHttpUrl(p.CanonicalOverride)
                    ? p.CanonicalOverride.Trim()
                    : $"{baseUrl}{p.Slug}";

                urlset.Add(new XElement(ns + "url",
                    new XElement(ns + "loc", loc),
                    new XElement(ns + "lastmod", p.UpdatedDate.ToString("yyyy-MM-dd")),
                    new XElement(ns + "changefreq", "monthly"),
                    new XElement(ns + "priority", "0.8")
                ));
            }

            var doc = new XDocument(new XDeclaration("1.0", "UTF-8", null), urlset);
            var sb = new StringBuilder();
            using (var sw = new Utf8StringWriter(sb))
            {
                doc.Save(sw);
            }

            var xml = sb.ToString();
            _cache.Set(key, xml, CacheDuration);
            return xml;
        }

        private sealed class Utf8StringWriter(StringBuilder sb) : StringWriter(sb)
        {
            public override Encoding Encoding => Encoding.UTF8;
        }
    }
}
