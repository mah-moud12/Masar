using Masar.Domain.Contract;
using Masar.Domain.Entities.Idenity;
using Masar.Services_Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly ITripService _tripService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(IUserServices userServices,ITripService tripService,UserManager<ApplicationUser> userManager)
        {
            _userServices = userServices;
            _tripService = tripService;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var countOfUsers = await _userManager.Users.CountAsync();
            ViewBag.CountOfEndUsers = countOfUsers;

            var countOfDrivers = await _tripService.GetCountOfTripsAsync();
            ViewBag.CountOfTrips = countOfDrivers;
            return View();
        }
    }
}
