using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize]
    public class Home : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
