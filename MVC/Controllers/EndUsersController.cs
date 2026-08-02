using Masar.Domain.Entities.Idenity;
using Masar.Services_Abstraction;
using Masar.Shared;
using Masar.Shared.UserModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MVC.Controllers
{
    [Authorize(Roles ="Admin")]
    public class EndUsersController : Controller
    {
        private readonly IUserServices _userServices;
        private readonly UserManager<ApplicationUser> _userManager;

        public EndUsersController(IUserServices userServices, UserManager<ApplicationUser> userManager)
        {
            _userServices = userServices;
            _userManager = userManager;
        }
        public async Task<ActionResult> Index([FromQuery] EndUserQueryParams queryParams)
        {
            #region Statistic

            var countOfEndUsers = await _userServices.GetCountOfEndUsers();
            ViewBag.CountOfEndUsers = countOfEndUsers;

            var today = DateTime.Today;
            var activeUsers = await _userManager.Users.CountAsync(u => u.LastActivityDate.HasValue && u.LastActivityDate.Value.Date >= today);
            ViewBag.ActiveUsers = activeUsers;

            var caregivers = await _userManager.GetUsersInRoleAsync("Caregiver");
            ViewBag.CountOfCaregivers = caregivers.Count;

            var thirtyDaysAgo = DateTime.Today.AddDays(-30);
            var diactiveUsers = await _userManager.Users.CountAsync(u => u.LastActivityDate.HasValue && u.LastActivityDate.Value.Date < thirtyDaysAgo);
            ViewBag.InactiveUsers = diactiveUsers;
            #endregion

            var users = await _userServices.GetAllUserAsync(queryParams);

            ViewBag.CurrentPage = queryParams.PageIndex;
            ViewBag.PageSize = queryParams.PageSize;
            ViewBag.SearchTerm = queryParams.Search;
            ViewBag.CurrentSort = queryParams.Sort;


            int totalItems = countOfEndUsers;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)queryParams.PageSize);
            ViewBag.TotalItems = totalItems;

            return View(users);
        }
        public async Task<ActionResult> Details(int id)
        {
            var user = await _userServices.GetUserDetailsAsync(id);
            return View(user);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateEndUserDTO createEndUserDTO)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error Message"] = "User Cannot Added, Check Missing Field";
                return View(nameof(Create),createEndUserDTO);
            }

            var result = await _userServices.AddUserAsync(createEndUserDTO);
            if (result)
            {
                TempData["Successed Message"] = "User Created Successfully";
            }
            else
            {
                TempData["Error Message"] = "User Failed To Create, Check Phone and Email";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<ActionResult> Edit(int Id)
        {
            if (Id <= 0)
            {
                TempData["Error Message"] = "Id Of User Cannot be 0 or Negative";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userServices.GetUserTOUpdate(Id);
            if (user is null)
            {
                TempData["Error Message"] = "User Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }
        [HttpPost]
        public async Task<ActionResult> Edit([FromRoute] int Id,UserUpdateViewModelDTO user)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Error Message", "User Cannot Updated, Check Missing Field");
                return View(nameof(Edit), user);
            }
            if (Id <= 0)
            {
                TempData["Error Message"] = "Id Of User Cannot be 0 or Negative";
                return RedirectToAction(nameof(Index));
            }

            var userAfterUpdate = await _userServices.UpdateUser(Id, user);
            if (userAfterUpdate)
            {
                TempData["Successed Message"] = "User Updated Successfully";
            }
            else
            {
                TempData["Error Message"] = "User Failed To Update, Check Phone and Email";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<ActionResult> Remove(int id)
        {

            if (id <= 0)
            {
                TempData["Error Message"] = "Id Of User Can Not be 0 or Negative";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userServices.GetUserDetailsAsync(id);
            if (user is null)
            {
                TempData["Error Message"] = "User Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> RemoveUser(int id)
        {
            if (id <= 0)
            {
                TempData["Error Message"] = "Id Of User Cannot be 0 or Negative";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userServices.DeleteUserAsync(id);
            if (user)
            {
                TempData["Successed Message"] = "User Removed Successfully";
            }
            else
            {
                TempData["Error Message"] = "User Failed To Remove";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
