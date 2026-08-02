using Masar.Domain.Entities.Idenity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Models.ViewModel;

namespace MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<ActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();

            var userViewModels = new List<UserViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);

                userViewModels.Add(new UserViewModel
                {
                    Id = u.Id,
                    DisplayName = u.FullName,
                    Email = u.Email!,
                    UserName = u.UserName!,
                    Roles = roles.ToList()
                });
            }
            return View(userViewModels);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            var roles = await _roleManager.Roles.ToListAsync();

            var userModel = new UserRoleViewModel
            {
                UserId = id,
                UserName = user?.UserName!,
                Roles = new List<UpdateRoleViewModel>()
            };

            foreach (var r in roles)
            {
                var roleModel = new UpdateRoleViewModel
                {
                    RoleId = r.Id,
                    Name = r.Name!,
                    IsSelected = await _userManager.IsInRoleAsync(user!, r.Name!)
                };
                userModel.Roles.Add(roleModel);
            }

            return View(userModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UserRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            var rolesForUser = await _userManager.GetRolesAsync(user);

            foreach (var role in model.Roles)
            {
                if (rolesForUser.Any(r => r == role.Name) && !role.IsSelected)
                {
                    await _userManager.RemoveFromRoleAsync(user, role.Name);
                }

                if (!rolesForUser.Any(r => r == role.Name) && role.IsSelected)
                {
                    await _userManager.AddToRoleAsync(user, role.Name);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
