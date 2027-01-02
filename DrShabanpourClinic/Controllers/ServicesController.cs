using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.ServiceItem;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class ServicesController : Controller
    {
        private readonly IServiceItem _serviceRepo;
        private readonly ClsToast _toast = new();

        public ServicesController(IServiceItem serviceRepo)
        {
            _serviceRepo = serviceRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index() => View(await _serviceRepo.GetAllAsync());

        [HttpGet]
        public async Task<IActionResult> Create(long? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                var item = await _serviceRepo.GetByIdAsync(id.Value);
                if (item == null) return NotFound();
                return View(item);
            }
            var all = await _serviceRepo.GetAllAsync();
            return View(new Table_Service { IsActive = true, SortOrder = all.Count + 1, IconKey = "thyroid" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table_Service model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _serviceRepo.SaveAsync(model);
            _toast.AddDbResult(TempData, result, model.ServiceID > 0 ? "خدمت با موفقیت ویرایش شد." : "خدمت جدید اضافه شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(long id)
        {
            var result = await _serviceRepo.ToggleActiveAsync(id);
            _toast.AddDbResult(TempData, result, "وضعیت نمایش تغییر کرد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveOrder(long id, bool moveUp)
        {
            var result = await _serviceRepo.MoveOrderAsync(id, moveUp);
            _toast.AddDbResult(TempData, result, "ترتیب چینش خدمت به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOrders(Dictionary<long, int> orders)
        {
            var result = await _serviceRepo.UpdateOrdersAsync(orders);
            _toast.AddDbResult(TempData, result, "ترتیب چینش تمام خدمات ذخیره و مرتب‌سازی شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _serviceRepo.DeleteAsync(id);
            _toast.AddDbResult(TempData, result, "خدمت حذف شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
