using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TallerKaizen.Controllers
{
    public class SAdminController : Controller
    {
        [Authorize(Roles = "FV-ADMIN")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
