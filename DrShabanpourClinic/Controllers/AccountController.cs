using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using DrShabanpourClinic.Core.Class;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.DomainModel;
using DrShabanpourClinic.Models.ViewModel.Account;
using DrShabanpourClinic.Repository.Interface.AuditLog;

namespace DrShabanpourClinic.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAuditLog _auditLog;
        private readonly IWebHostEnvironment _env;
        private readonly ClsToast _toast = new();

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IAuditLog auditLog,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _auditLog = auditLog;
            _env = env;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
                return RedirectToAction("Index", "AdminDashboard");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userName = model.UserName.Trim();
            var user = await _userManager.FindByNameAsync(userName);

            // Prevent user enumeration with generic error message
            if (user == null || !user.IsActive)
            {
                await _auditLog.LogAsync(AuditActionType.LoginFailed, "Auth", null,
                    "تلاش ورود ناموفق (نام کاربری نامعتبر یا غیرفعال)", isSuccess: false, overrideUserName: userName);
                ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور نادرست است.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                user.LastLoginDate = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
                await _auditLog.LogAsync(AuditActionType.LoginSuccess, "Auth", user.Id,
                    "ورود موفق به داشبورد مدیریت", isSuccess: true, overrideUserName: user.UserName, overrideUserId: user.Id);

                if (user.MustChangePassword)
                    return RedirectToAction(nameof(ChangePassword), new { forced = true });

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return LocalRedirect(model.ReturnUrl);

                return RedirectToAction("Index", "AdminDashboard");
            }

            if (result.IsLockedOut)
            {
                await _auditLog.LogAsync(AuditActionType.LoginLockedOut, "Auth", user.Id,
                    "حساب کاربری به دلیل ۵ تلاش ناموفق موقتاً قفل شد (۱۵ دقیقه)", isSuccess: false, overrideUserName: user.UserName, overrideUserId: user.Id);
                ModelState.AddModelError(string.Empty, "به دلیل تلاش‌های ناموفق متعدد، حساب شما به مدت ۱۵ دقیقه قفل شده است.");
                return View(model);
            }

            await _auditLog.LogAsync(AuditActionType.LoginFailed, "Auth", user.Id,
                "ورود ناموفق (رمز عبور نادرست)", isSuccess: false, overrideUserName: user.UserName, overrideUserId: user.Id);
            ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور نادرست است.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userId = _userManager.GetUserId(User);
            var userName = User.Identity?.Name ?? "unknown";
            await _signInManager.SignOutAsync();
            await _auditLog.LogAsync(AuditActionType.Logout, "Auth", userId, "خروج از داشبورد مدیریت", isSuccess: true, overrideUserName: userName, overrideUserId: userId);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> ChangePassword(bool forced = false)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            return View(new ChangePasswordViewModel { IsForced = forced || user.MustChangePassword });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            model.IsForced = user.MustChangePassword;
            if (!ModelState.IsValid)
                return View(model);

            if (model.CurrentPassword == model.NewPassword)
            {
                ModelState.AddModelError(nameof(model.NewPassword), "رمز عبور جدید نباید با رمز عبور فعلی یکسان باشد.");
                return View(model);
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, TranslateIdentityError(err));
                return View(model);
            }

            user.MustChangePassword = false;
            user.LastPasswordChangeDate = DateTime.UtcNow;
            await _userManager.UpdateSecurityStampAsync(user);
            await _userManager.UpdateAsync(user);
            await _signInManager.RefreshSignInAsync(user);

            // Auto-remove bootstrap credentials file after initial password is changed
            var bootstrapPath = Path.Combine(_env.ContentRootPath, "App_Data", "initial-admin-credentials.txt");
            if (System.IO.File.Exists(bootstrapPath))
            {
                try { System.IO.File.Delete(bootstrapPath); } catch { }
            }

            await _auditLog.LogAsync(AuditActionType.PasswordChanged, "Auth", user.Id, "تغییر موفق رمز عبور کاربر");
            _toast.AddMessage(TempData, "رمز عبور شما با موفقیت تغییر یافت.", ToastType.Success);
            return RedirectToAction("Index", "AdminDashboard");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        private static string TranslateIdentityError(IdentityError error) => error.Code switch
        {
            "PasswordMismatch" => "رمز عبور فعلی نادرست است.",
            "PasswordTooShort" => "رمز عبور باید حداقل ۱۰ کاراکتر باشد.",
            "PasswordRequiresDigit" => "رمز عبور باید شامل حداقل یک عدد باشد.",
            "PasswordRequiresLower" => "رمز عبور باید شامل حداقل یک حرف کوچک انگلیسی باشد.",
            "PasswordRequiresUpper" => "رمز عبور باید شامل حداقل یک حرف بزرگ انگلیسی باشد.",
            "PasswordRequiresNonAlphanumeric" => "رمز عبور باید شامل حداقل یک کاراکتر ویژه (!@#$%...) باشد.",
            "PasswordRequiresUniqueChars" => "رمز عبور باید حداقل ۴ کاراکتر متفاوت داشته باشد.",
            _ => error.Description
        };
    }
}
