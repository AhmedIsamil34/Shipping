using Microsoft.AspNetCore.Mvc;

namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    public class Home : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
