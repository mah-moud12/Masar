using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            try
            {
                return View("Home");
            }
            catch (Exception ex) 
            { 
                Console.WriteLine($"An error occurred: {ex.Message}");
                
                return View("Error");
            }
            
        }
        public IActionResult Feature()
        {
            try
            {
                return View("Feature");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");

                return View("Error");
            }
        }
        public IActionResult About()
        {
            try
            {
                return View("About");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");

                return View("Error");
            }
        }
        public IActionResult Download()
        {
            try
            {
                return View("Download");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");

                return View("Error");
            }
        }
    }
}