using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Repository.Interface.GuidanceItem;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class GuidanceController : Controller
    {
        private readonly IGuidanceItem _guidanceRepo;
        private readonly ClsToast _toast = new();

        public GuidanceController(IGuidanceItem guidanceRepo)
        {
            _guidanceRepo = guidanceRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? groupType)
        {
            ViewData["GroupType"] = groupType;
            return View(await _guidanceRepo.GetAllAsync(groupType));
        }

        [HttpGet]
        public async Task<IActionResult> Create(long? id, int? groupType)
        {
            if (id.HasValue && id.Value > 0)
            {
                var item = await _guidanceRepo.GetByIdAsync(id.Value);
                if (item == null) return NotFound();
                return View(item);
            }
            var gType = groupType is 1 or 2 ? groupType.Value : 1;
            var all = await _guidanceRepo.GetAllAsync(gType);
            return View(new Table_GuidanceItem
            {
                GroupType = gType,
                MarkerText = gType == 1 ? "✓" : (all.Count + 1).ToString(),
                SortOrder = all.Count + 1,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table_GuidanceItem model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _guidanceRepo.SaveAsync(model);
            _toast.AddDbResult(TempData, result);
            return RedirectToAction(nameof(Index), new { groupType = model.GroupType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(long id, int? groupType)
        {
            var result = await _guidanceRepo.ToggleActiveAsync(id);
            _toast.AddDbResult(TempData, result, "وضعیت نمایش تغییر کرد.");
            return RedirectToAction(nameof(Index), new { groupType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveOrder(long id, bool moveUp, int? groupType)
        {
            var result = await _guidanceRepo.MoveOrderAsync(id, moveUp);
            _toast.AddDbResult(TempData, result, "ترتیب چینش مورد راهنما به‌روزرسانی شد.");
            return RedirectToAction(nameof(Index), new { groupType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOrders(Dictionary<long, int> orders, int? groupType)
        {
            var result = await _guidanceRepo.UpdateOrdersAsync(orders);
            _toast.AddDbResult(TempData, result, "ترتیب چینش موارد راهنما ذخیره شد.");
            return RedirectToAction(nameof(Index), new { groupType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id, int? groupType)
        {
            var result = await _guidanceRepo.DeleteAsync(id);
            _toast.AddDbResult(TempData, result, "مورد حذف شد.");
            return RedirectToAction(nameof(Index), new { groupType });
        }
    }
}
