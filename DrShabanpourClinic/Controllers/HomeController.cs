using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DrShabanpourClinic.Repository.Interface.PublicSite;

namespace DrShabanpourClinic.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IPublicSite _publicSite;

        public HomeController(IPublicSite publicSite)
        {
            _publicSite = publicSite;
        }

        [HttpGet]
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept-Encoding")]
        public async Task<IActionResult> Index()
        {
            var model = await _publicSite.GetHomePageAsync();
            return View(model);
        }

        [HttpGet]
        [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any, VaryByHeader = "Accept-Encoding")]
        public async Task<IActionResult> SeoPage(string slug)
        {
            var model = await _publicSite.GetSeoPageAsync(slug);
            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpGet]
        [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> Robots()
        {
            var content = await _publicSite.GetRobotsTxtAsync();
            return Content(content, "text/plain; charset=utf-8", Encoding.UTF8);
        }

        [HttpGet]
        [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Any)]
        public async Task<IActionResult> Sitemap()
        {
            var xml = await _publicSite.GetSitemapXmlAsync();
            return Content(xml, "application/xml; charset=utf-8", Encoding.UTF8);
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            ViewData["StatusCode"] = 500;
            ViewData["Title"] = "خطای غیرمنتظره";
            ViewData["Message"] = "متأسفانه در پردازش درخواست شما خطایی رخ داد. لطفاً چند لحظه بعد دوباره تلاش کنید.";
            return View("Error");
        }

        [HttpGet("/Home/StatusCode/{id:int}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HttpStatus(int id)
        {
            Response.StatusCode = id is >= 400 and <= 599 ? id : 404;
            ViewData["StatusCode"] = Response.StatusCode;
            ViewData["Title"] = Response.StatusCode == 404 ? "صفحه مورد نظر یافت نشد" : "خطا در دسترسی";
            ViewData["Message"] = Response.StatusCode switch
            {
                404 => "آدرس درخواستی در این وب‌سایت وجود ندارد یا جابه‌جا شده است.",
                403 => "شما مجوز دسترسی به این بخش را ندارید.",
                _ => "در حال حاضر امکان نمایش این صفحه وجود ندارد."
            };
            return View("Error");
        }
    }
}
