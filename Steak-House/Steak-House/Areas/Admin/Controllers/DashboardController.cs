using Microsoft.AspNetCore.Mvc;

namespace Steak_House.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
    
}
