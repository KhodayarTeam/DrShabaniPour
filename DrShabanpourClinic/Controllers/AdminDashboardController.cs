using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.ViewModel.Admin;
using DrShabanpourClinic.Repository.Interface.AuditLog;
using DrShabanpourClinic.Repository.Interface.FaqItem;
using DrShabanpourClinic.Repository.Interface.GuidanceItem;
using DrShabanpourClinic.Repository.Interface.MediaFile;
using DrShabanpourClinic.Repository.Interface.NavItem;
using DrShabanpourClinic.Repository.Interface.SeoPage;
using DrShabanpourClinic.Repository.Interface.SeoSetting;
using DrShabanpourClinic.Repository.Interface.ServiceItem;
using DrShabanpourClinic.Repository.Interface.SiteCache;
using DrShabanpourClinic.Repository.Interface.SiteSetting;
using DrShabanpourClinic.Repository.Interface.WorkingDay;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class AdminDashboardController : Controller
    {
        private readonly ISiteSetting _siteSetting;
        private readonly ISeoSetting _seoSetting;
        private readonly IServiceItem _services;
        private readonly IGuidanceItem _guidance;
        private readonly IWorkingDay _workingDays;
        private readonly IFaqItem _faqs;
        private readonly INavItem _navItems;
        private readonly ISeoPage _seoPages;
        private readonly IMediaFile _mediaFiles;
        private readonly IAuditLog _auditLog;
        private readonly ISiteCache _siteCache;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ClsToast _toast = new();

        public AdminDashboardController(
            ISiteSetting siteSetting,
            ISeoSetting seoSetting,
            IServiceItem services,
            IGuidanceItem guidance,
            IWorkingDay workingDays,
            IFaqItem faqs,
            INavItem navItems,
            ISeoPage seoPages,
            IMediaFile mediaFiles,
            IAuditLog auditLog,
            ISiteCache siteCache,
            UserManager<ApplicationUser> userManager)
        {
            _siteSetting = siteSetting;
            _seoSetting = seoSetting;
            _services = services;
            _guidance = guidance;
            _workingDays = workingDays;
            _faqs = faqs;
            _navItems = navItems;
            _seoPages = seoPages;
            _mediaFiles = mediaFiles;
            _auditLog = auditLog;
            _siteCache = siteCache;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var site = await _siteSetting.GetAsync();
            var seo = await _seoSetting.GetAsync();
            var services = await _services.GetAllAsync();
            var guidance = await _guidance.GetAllAsync();
            var days = await _workingDays.GetAllAsync();
            var faqs = await _faqs.GetAllAsync();
            var nav = await _navItems.GetAllAsync();
            var seoPages = await _seoPages.GetAllAsync();
            var media = await _mediaFiles.GetAllAsync();
            var recentLogs = await _auditLog.GetRecentAsync(10);
            var failedLogins = await _auditLog.CountFailedLoginsSinceAsync(DateTime.UtcNow.AddHours(-24));
            var usersCount = _userManager.Users.Count();

            var vm = new DashboardViewModel
            {
                ServicesCount = services.Count,
                ActiveServicesCount = services.Count(x => x.IsActive),
                GuidanceCount = guidance.Count,
                WorkingDaysCount = days.Count,
                FaqsCount = faqs.Count,
                NavItemsCount = nav.Count,
                SeoPagesCount = seoPages.Count,
                PublishedSeoPagesCount = seoPages.Count(x => x.IsPublished),
                MediaFilesCount = media.Count,
                UsersCount = usersCount,
                FailedLoginsLast24h = failedLogins,
                LastSiteUpdate = site.UpdatedDate,
                LastSeoUpdate = seo.UpdatedDate,
                CanonicalUrl = seo.CanonicalUrl,
                HasGoogleVerification = !string.IsNullOrWhiteSpace(seo.GoogleSiteVerification),
                HasOpeningHours = !string.IsNullOrWhiteSpace(seo.SchemaOpeningTime) && !string.IsNullOrWhiteSpace(seo.SchemaClosingTime),
                HasPostalCode = !string.IsNullOrWhiteSpace(seo.SchemaPostalCode),
                HasSameAsLinks = ClsSchemaBuilder.ParseStringListJson(seo.SchemaSameAsJson).Count > 0,
                RecentAuditLogs = recentLogs
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCache()
        {
            _siteCache.InvalidateAll();
            await _auditLog.LogAsync(AuditActionType.CacheCleared, "Cache", null, "پاک‌سازی دستی کش صفحات عمومی و سئو");
            _toast.AddMessage(TempData, "کش صفحات عمومی، نقشه سایت و robots.txt با موفقیت پاک‌سازی شد.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }
    }
}
