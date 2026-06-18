using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TallerKaizen.Models;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }


        public IActionResult Index(LoginView model)
        {

            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("FV-SV-TALLER"))
                {
                    return RedirectToAction("Index", "OrdenAdmin");
                }
                else if (User.IsInRole("FV-USUARIO-TALLER"))
                {
                    return RedirectToAction("Index", "OrdenUsuario");
                }
            }

            ViewBag.ErrorLogin = TempData["ErrorLogin"];


            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            ViewBag.Ruta = exceptionFeature?.Path;
            ViewBag.Error = exceptionFeature?.Error?.Message;

            return View();
        }
    }
}
