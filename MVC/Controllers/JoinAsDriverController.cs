using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class JoinAsDriverController : Controller
    {
        public IActionResult Showform()
        {
            try
            {
                return View("JoinAsDriver");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return View("Error");
            }
        }
    }
}
