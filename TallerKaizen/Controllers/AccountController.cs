using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class AccountController : Controller
    {
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
