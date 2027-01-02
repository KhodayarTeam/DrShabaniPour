using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.ViewModel.Admin;
using DrShabanpourClinic.Repository.Interface.AuditLog;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuditLog _auditLog;
        private readonly ClsToast _toast = new();

        public UsersController(UserManager<ApplicationUser> userManager, IAuditLog auditLog)
        {
            _userManager = userManager;
            _auditLog = auditLog;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.AsNoTracking().OrderByDescending(x => x.CreatedDate).ToListAsync();
            var list = new List<UserListItemViewModel>();
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                list.Add(new UserListItemViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName ?? string.Empty,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? "Editor",
                    IsActive = u.IsActive,
                    MustChangePassword = u.MustChangePassword,
                    IsLockedOut = u.LockoutEnd.HasValue && u.LockoutEnd.Value > DateTimeOffset.UtcNow,
                    LastLoginDate = u.LastLoginDate
                });
            }
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new CreateUserViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (model.Role is not ("Admin" or "Editor"))
                ModelState.AddModelError(nameof(model.Role), "نقش کاربری نامعتبر است.");

            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true,
                FullName = model.FullName.Trim(),
                IsActive = true,
                MustChangePassword = model.MustChangePassword,
                CreatedDate = DateTime.UtcNow
            };

            var res = await _userManager.CreateAsync(user, model.Password);
            if (!res.Succeeded)
            {
                foreach (var err in res.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            await _auditLog.LogAsync(AuditActionType.UserCreated, nameof(ApplicationUser), user.Id, $"ایجاد کاربر «{user.UserName}» با نقش {model.Role}");
            _toast.AddMessage(TempData, $"کاربر «{user.UserName}» با موفقیت ایجاد شد.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(new ResetUserPasswordViewModel { UserId = user.Id, UserName = user.UserName ?? string.Empty });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetUserPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var res = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            if (!res.Succeeded)
            {
                foreach (var err in res.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return View(model);
            }

            user.MustChangePassword = model.MustChangePassword;
            user.LockoutEnd = null;
            await _userManager.UpdateSecurityStampAsync(user);
            await _userManager.UpdateAsync(user);

            await _auditLog.LogAsync(AuditActionType.PasswordChanged, nameof(ApplicationUser), user.Id, $"بازنشانی رمز عبور کاربر «{user.UserName}» توسط مدیر");
            _toast.AddMessage(TempData, $"رمز عبور کاربر «{user.UserName}» بازنشانی شد.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            var currentId = _userManager.GetUserId(User);
            if (id == currentId)
            {
                _toast.AddMessage(TempData, "نمی‌توانید حساب خودتان را غیرفعال کنید.", ToastType.Warning);
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _userManager.UpdateSecurityStampAsync(user);
            await _userManager.UpdateAsync(user);
            await _auditLog.LogAsync(AuditActionType.UserLocked, nameof(ApplicationUser), user.Id, $"تغییر وضعیت حساب «{user.UserName}» به {(user.IsActive ? "فعال" : "غیرفعال")}");
            _toast.AddMessage(TempData, "وضعیت حساب کاربری به‌روزرسانی شد.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);
            await _auditLog.LogAsync(AuditActionType.UserUpdated, nameof(ApplicationUser), user.Id, $"رفع قفل حساب کاربری «{user.UserName}»");
            _toast.AddMessage(TempData, $"قفل حساب «{user.UserName}» برداشته شد.", ToastType.Success);
            return RedirectToAction(nameof(Index));
        }
    }
}
