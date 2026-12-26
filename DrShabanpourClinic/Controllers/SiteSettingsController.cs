using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.SiteSetting;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class SiteSettingsController : Controller
    {
        private readonly ISiteSetting _siteSetting;
        private readonly ClsToast _toast = new();

        public SiteSettingsController(ISiteSetting siteSetting)
        {
            _siteSetting = siteSetting;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _siteSetting.GetAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Table_SiteSetting model)
        {
            if (!ClsSecurity.IsSafeAbsoluteHttpUrl(model.BookingUrl))
                ModelState.AddModelError(nameof(model.BookingUrl), "لینک نوبت‌دهی باید با http:// یا https:// معتبر شروع شود.");

            if (!ClsSecurity.IsSafeAbsoluteHttpUrl(model.MapExternalUrl))
                ModelState.AddModelError(nameof(model.MapExternalUrl), "لینک مسیریابی باید یک آدرس http/https معتبر باشد.");

            if (!string.IsNullOrWhiteSpace(model.MapEmbedUrl) && !ClsSecurity.IsAllowedMapEmbedUrl(model.MapEmbedUrl))
                ModelState.AddModelError(nameof(model.MapEmbedUrl), "آدرس iframe نقشه باید متعلق به OpenStreetMap، Google Maps Embed یا Neshan Iframe باشد.");

            if (!ModelState.IsValid)
            {
                _toast.AddMessage(TempData, "لطفاً خطاهای فرم را بررسی و اصلاح کنید.", ToastType.Warning);
                return View(model);
            }

            var result = await _siteSetting.UpdateAsync(model);
            _toast.AddDbResult(TempData, result, "تمام تنظیمات و متون صفحه اصلی با موفقیت ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
