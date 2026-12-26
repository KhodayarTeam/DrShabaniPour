using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Repository.Interface.AuditLog;

namespace DrShabanpourClinic.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : Controller
    {
        private readonly IAuditLog _auditLog;

        public AuditLogsController(IAuditLog auditLog)
        {
            _auditLog = auditLog;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, int? actionType, bool? isSuccess, int page = 1)
        {
            var vm = await _auditLog.GetPagedAsync(search, actionType, isSuccess, page, 30);
            return View(vm);
        }
    }
}
