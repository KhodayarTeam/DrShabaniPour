using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.PublicModel;
using DrShabanpourClinic.Repository.Interface.NavItem;
using DrShabanpourClinic.Repository.Interface.SeoPage;
using DrShabanpourClinic.Repository.Interface.SeoSetting;
using DrShabanpourClinic.Repository.Interface.SiteSetting;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class SeoPagesController : Controller
    {
        private readonly ISeoPage _repo;
        private readonly ISiteSetting _siteSetting;
        private readonly ISeoSetting _seoSetting;
        private readonly INavItem _navItems;
        private readonly ClsToast _toast = new();

        public SeoPagesController(ISeoPage repo, ISiteSetting siteSetting, ISeoSetting seoSetting, INavItem navItems)
        {
            _repo = repo;
            _siteSetting = siteSetting;
            _seoSetting = seoSetting;
            _navItems = navItems;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

        [HttpGet]
        public async Task<IActionResult> Create(long? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                var item = await _repo.GetByIdAsync(id.Value);
                if (item == null) return NotFound();
                return View(item);
            }
            var all = await _repo.GetAllAsync();
            return View(new Table_SeoPage { SortOrder = all.Count + 1, Kicker = "خدمات تخصصی" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table_SeoPage model)
        {
            if (ClsSecurity.NormalizeSlug(model.Slug) == null)
                ModelState.AddModelError(nameof(model.Slug), "نامک (Slug) نامعتبر یا رزرو شده است. فقط از حروف انگلیسی کوچک، عدد و خط تیره استفاده کنید (مثل thyroid-ahvaz).");

            if (!string.IsNullOrWhiteSpace(model.CanonicalOverride) && !ClsSecurity.IsSafeAbsoluteHttpUrl(model.CanonicalOverride))
                ModelState.AddModelError(nameof(model.CanonicalOverride), "آدرس Canonical باید با https:// یا http:// معتبر شروع شود.");

            if (!ModelState.IsValid) return View(model);

            var result = await _repo.SaveAsync(model);
            if (result == SaveChangesResult.Result.Duplicate)
            {
                ModelState.AddModelError(nameof(model.Slug), "این نامک (Slug) قبلاً ثبت شده است.");
                return View(model);
            }

            _toast.AddDbResult(TempData, result, "صفحه تخصصی ذخیره شد (HTML به‌صورت خودکار پاک‌سازی امنیتی شد).");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Preview(long id)
        {
            var page = await _repo.GetByIdAsync(id);
            if (page == null) return NotFound();

            var site = await _siteSetting.GetAsync();
            var seo = await _seoSetting.GetAsync();
            var nav = await _navItems.GetAllAsync();
            var baseUrl = ClsSchemaBuilder.NormalizeBaseUrl(seo.CanonicalUrl);

            var vm = new SeoPagePublicModel
            {
                Site = site,
                Seo = seo,
                Page = page,
                HeaderNavItems = nav.Where(x => x.IsActive && x.Location == (int)NavLocation.HeaderDesktop).ToList(),
                MobileNavItems = nav.Where(x => x.IsActive && x.Location == (int)NavLocation.MobileDrawer).ToList(),
                FooterNavItems = nav.Where(x => x.IsActive && x.Location == (int)NavLocation.Footer).ToList(),
                RelatedPages = new List<Table_SeoPage>(),
                CanonicalUrl = $"{baseUrl}{page.Slug}",
                AbsoluteOgImageUrl = ClsSchemaBuilder.ToAbsoluteUrl(baseUrl, site.OgImagePath),
                SchemaJsonLd = ClsSchemaBuilder.BuildSeoPageJsonLd(site, seo, page)
            };

            return View("~/Views/Home/SeoPage.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(long id)
        {
            var result = await _repo.TogglePublishAsync(id);
            _toast.AddDbResult(TempData, result, "وضعیت انتشار صفحه تغییر کرد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveOrder(long id, bool moveUp)
        {
            var result = await _repo.MoveOrderAsync(id, moveUp);
            _toast.AddDbResult(TempData, result, "ترتیب چینش صفحه تخصصی به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOrders(Dictionary<long, int> orders)
        {
            var result = await _repo.UpdateOrdersAsync(orders);
            _toast.AddDbResult(TempData, result, "ترتیب چینش صفحات تخصصی سئو ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _repo.DeleteAsync(id);
            _toast.AddDbResult(TempData, result, "صفحه تخصصی حذف شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
