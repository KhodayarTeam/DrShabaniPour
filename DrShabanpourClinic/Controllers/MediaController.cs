using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.ViewModel.Admin;
using DrShabanpourClinic.Repository.Interface.MediaFile;
using DrShabanpourClinic.Repository.Interface.SiteSetting;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class MediaController : Controller
    {
        private readonly IMediaFile _mediaRepo;
        private readonly ISiteSetting _siteSetting;
        private readonly ClsToast _toast = new();

        public MediaController(IMediaFile mediaRepo, ISiteSetting siteSetting)
        {
            _mediaRepo = mediaRepo;
            _siteSetting = siteSetting;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new MediaUploadViewModel
            {
                Items = await _mediaRepo.GetAllAsync(),
                CurrentSiteSetting = await _siteSetting.GetAsync()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("upload")]
        [RequestSizeLimit(3 * 1024 * 1024)]
        public async Task<IActionResult> Upload(IFormFile? file, int purpose = 0)
        {
            if (file == null)
            {
                _toast.AddMessage(TempData, "لطفاً یک فایل انتخاب کنید.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            if (!System.Enum.IsDefined(typeof(MediaPurpose), purpose))
                purpose = 0;

            var (result, error, _) = await _mediaRepo.UploadAsync(file, (MediaPurpose)purpose);
            if (result == SaveChangesResult.Result.Save)
                _toast.AddMessage(TempData, "فایل با اعتبارسنجی امنیتی کامل آپلود و ذخیره شد.", ToastType.Success);
            else
                _toast.AddMessage(TempData, error ?? "خطا در آپلود فایل.", ToastType.Error);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(long id, int purpose)
        {
            if (!System.Enum.IsDefined(typeof(MediaPurpose), purpose) || purpose == 0)
            {
                _toast.AddMessage(TempData, "نقش تصویر نامعتبر است.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            var result = await _mediaRepo.AssignToPurposeAsync(id, (MediaPurpose)purpose);
            _toast.AddDbResult(TempData, result, "تصویر با موفقیت به بخش انتخاب‌شده اختصاص داده شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _mediaRepo.DeleteAsync(id);
            if (result == SaveChangesResult.Result.Error)
                _toast.AddMessage(TempData, "این فایل هم‌اکنون در تنظیمات سایت در حال استفاده است و امکان حذف آن وجود ندارد.", ToastType.Warning);
            else
                _toast.AddDbResult(TempData, result, "فایل با موفقیت حذف شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
