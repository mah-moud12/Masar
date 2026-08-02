using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class DriverController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> ViewDetails()
        {
            return View();
        }
    }
}
