using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.WorkingDay;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class WorkingDaysController : Controller
    {
        private readonly IWorkingDay _repo;
        private readonly ClsToast _toast = new();

        public WorkingDaysController(IWorkingDay repo)
        {
            _repo = repo;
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
            return View(new Table_WorkingDay { IsActive = true, SortOrder = all.Count + 1, ShiftText = "نوبت صبح" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table_WorkingDay model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _repo.SaveAsync(model);
            _toast.AddDbResult(TempData, result);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(long id)
        {
            var result = await _repo.ToggleActiveAsync(id);
            _toast.AddDbResult(TempData, result, "وضعیت نمایش تغییر کرد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveOrder(long id, bool moveUp)
        {
            var result = await _repo.MoveOrderAsync(id, moveUp);
            _toast.AddDbResult(TempData, result, "ترتیب چینش روز کاری به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOrders(Dictionary<long, int> orders)
        {
            var result = await _repo.UpdateOrdersAsync(orders);
            _toast.AddDbResult(TempData, result, "ترتیب چینش روزهای کاری ذخیره شد.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _repo.DeleteAsync(id);
            _toast.AddDbResult(TempData, result, "روز کاری حذف شد.");
            return RedirectToAction(nameof(Index));
        }
    }
}
