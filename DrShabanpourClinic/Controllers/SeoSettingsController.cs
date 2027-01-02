using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.ViewModel.Admin;
using DrShabanpourClinic.Repository.Interface.FaqItem;
using DrShabanpourClinic.Repository.Interface.SeoSetting;
using DrShabanpourClinic.Repository.Interface.SiteSetting;
using DrShabanpourClinic.Repository.Interface.WorkingDay;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class SeoSettingsController : Controller
    {
        private readonly ISeoSetting _seoSetting;
        private readonly ISiteSetting _siteSetting;
        private readonly IWorkingDay _workingDays;
        private readonly IFaqItem _faqs;
        private readonly ClsToast _toast = new();

        public SeoSettingsController(
            ISeoSetting seoSetting,
            ISiteSetting siteSetting,
            IWorkingDay workingDays,
            IFaqItem faqs)
        {
            _seoSetting = seoSetting;
            _siteSetting = siteSetting;
            _workingDays = workingDays;
            _faqs = faqs;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var seo = await _seoSetting.GetAsync();
            var site = await _siteSetting.GetAsync();
            var days = await _workingDays.GetAllAsync();
            var faqs = await _faqs.GetAllAsync();

            var sameAsList = ClsSchemaBuilder.ParseStringListJson(seo.SchemaSameAsJson);
            var vm = new SeoSettingViewModel
            {
                Setting = seo,
                SameAsLines = string.Join(Environment.NewLine, sameAsList),
                PreviewJsonLd = ClsSchemaBuilder.BuildHomeJsonLd(site, seo, days, faqs)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SeoSettingViewModel model)
        {
            if (!ClsSecurity.IsSafeAbsoluteHttpUrl(model.Setting.CanonicalUrl))
                ModelState.AddModelError("Setting.CanonicalUrl", "آدرس Canonical باید با https:// یا http:// معتبر شروع شود.");

            if (!ModelState.IsValid)
            {
                var site = await _siteSetting.GetAsync();
                var days = await _workingDays.GetAllAsync();
                var faqs = await _faqs.GetAllAsync();
                model.PreviewJsonLd = ClsSchemaBuilder.BuildHomeJsonLd(site, model.Setting, days, faqs);
                _toast.AddMessage(TempData, "لطفاً خطاهای فرم سئو را اصلاح کنید.", ToastType.Warning);
                return View(model);
            }

            var result = await _seoSetting.UpdateAsync(model.Setting, model.SameAsLines);
            _toast.AddDbResult(TempData, result, "تنظیمات سئو، متاتگ‌ها، Schema، robots.txt و sitemap.xml ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
