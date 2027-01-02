using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.NavItem;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class NavItemsController : Controller
    {
        private readonly INavItem _repo;
        private readonly ClsToast _toast = new();

        public NavItemsController(INavItem repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? location)
        {
            ViewData["Location"] = location;
            return View(await _repo.GetAllAsync(location));
        }

        [HttpGet]
        public async Task<IActionResult> Create(long? id, int? location)
        {
            if (id.HasValue && id.Value > 0)
            {
                var item = await _repo.GetByIdAsync(id.Value);
                if (item == null) return NotFound();
                return View(item);
            }
            var loc = location is 1 or 2 or 3 ? location.Value : 1;
            var all = await _repo.GetAllAsync(loc);
            return View(new Table_NavItem { Location = loc, IsActive = true, SortOrder = all.Count + 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table_NavItem model)
        {
            if (!ClsSecurity.IsSafeUrl(model.Url))
                ModelState.AddModelError(nameof(model.Url), "آدرس لینک نامعتبر است (فقط #anchor، مسیر نسبی /، http/https، tel یا mailto مجاز است).");

            if (!ModelState.IsValid) return View(model);
            var result = await _repo.SaveAsync(model);
            _toast.AddDbResult(TempData, result);
            return RedirectToAction(nameof(Index), new { location = model.Location });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(long id, int? location)
        {
            var result = await _repo.ToggleActiveAsync(id);
            _toast.AddDbResult(TempData, result, "وضعیت نمایش تغییر کرد.");
            return RedirectToAction(nameof(Index), new { location });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveOrder(long id, bool moveUp, int? location)
        {
            var result = await _repo.MoveOrderAsync(id, moveUp);
            _toast.AddDbResult(TempData, result, "ترتیب چینش لینک منو به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index), new { location });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOrders(Dictionary<long, int> orders, int? location)
        {
            var result = await _repo.UpdateOrdersAsync(orders);
            _toast.AddDbResult(TempData, result, "ترتیب چینش لینک‌های منو ذخیره شد.");
            return RedirectToAction(nameof(Index), new { location });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id, int? location)
        {
            var result = await _repo.DeleteAsync(id);
            _toast.AddDbResult(TempData, result, "لینک منو حذف شد.");
            return RedirectToAction(nameof(Index), new { location });
        }
    }
}
