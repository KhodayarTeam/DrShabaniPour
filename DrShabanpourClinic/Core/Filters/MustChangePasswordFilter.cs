using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DrShabanpourClinic.Models.DomainModel;

namespace DrShabanpourClinic.Core.Filters
{
    public class MustChangePasswordFilter : IAsyncActionFilter
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public MustChangePasswordFilter(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var userPrincipal = context.HttpContext.User;
            if (userPrincipal.Identity?.IsAuthenticated == true)
            {
                var controller = context.RouteData.Values["controller"]?.ToString() ?? string.Empty;
                var action = context.RouteData.Values["action"]?.ToString() ?? string.Empty;

                bool isExempt =
                    controller.Equals("Home", StringComparison.OrdinalIgnoreCase) ||
                    (controller.Equals("Account", StringComparison.OrdinalIgnoreCase) &&
                     (action.Equals("ChangePassword", StringComparison.OrdinalIgnoreCase) ||
                      action.Equals("Logout", StringComparison.OrdinalIgnoreCase) ||
                      action.Equals("AccessDenied", StringComparison.OrdinalIgnoreCase)));

                if (!isExempt)
                {
                    var appUser = await _userManager.GetUserAsync(userPrincipal);
                    if (appUser == null || !appUser.IsActive)
                    {
                        context.Result = new RedirectToActionResult("Logout", "Account", null);
                        return;
                    }

                    if (appUser.MustChangePassword)
                    {
                        context.Result = new RedirectToActionResult("ChangePassword", "Account", new { forced = true });
                        return;
                    }
                }
            }

            await next();
        }
    }
}
