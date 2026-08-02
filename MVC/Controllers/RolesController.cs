using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Models.ViewModel;

namespace MVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }
        public async Task<IActionResult> Index()
        {
            var Roles = await _roleManager.Roles.ToListAsync();
            return View(Roles);
        }
        [HttpPost]
        public async Task<ActionResult> Create(RoleViewModel roleViewModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error Message"] = "Check Your Input Data";
                return RedirectToAction(nameof(Index));
            }
            var roleExist = await _roleManager.RoleExistsAsync(roleViewModel.Name);
            if (roleExist)
            {
                TempData["Error Message"] = "Role already Exist";
                return View(nameof(Index),await _roleManager.Roles.ToListAsync());
            }
            else
            {
                TempData["Successed Message"] = "Role Created Successfully";
                await _roleManager.CreateAsync(new IdentityRole() { Name = roleViewModel.Name });
                
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<ActionResult> Edit(string Id)
        {
            var role = await _roleManager.FindByIdAsync(Id);
            if (role is not null)
            {
                var toUpdateRole = new UpdateRoleViewModel()
                {
                    RoleId = Id,
                    Name = role.Name!
                };
                return View(toUpdateRole);
            }
            else
            {
                TempData["Error Message"] = "Role Not Exist";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        public async Task<ActionResult> Edit(UpdateRoleViewModel updateRoleViewModel)
        {
            if(ModelState.IsValid)
            {
                var roleExist  = await _roleManager.RoleExistsAsync(roleName: updateRoleViewModel.Name);
                if(!roleExist)
                {
                    var role = await _roleManager.FindByIdAsync(updateRoleViewModel.RoleId);
                    if (role is not null)
                    {
                        role.Name = updateRoleViewModel.Name;
                        await _roleManager.UpdateAsync(role);
                        TempData["Successed Message"] = "Role Updated Successfully";
                    }
                    
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["Error Message"] = "Role already Exist";
                    return View(nameof(Index), await _roleManager.Roles.ToListAsync());
                }
            }
            else
            {
                TempData["Error Message"] = "Check Your Input Data";
                return View(nameof(Index), await _roleManager.Roles.ToListAsync());
            }
        }
                
        public async Task<ActionResult> Delete(string Id)
        {
            var role = await _roleManager.FindByIdAsync(Id);
            if (role is not null)
                await _roleManager.DeleteAsync(role);

            return RedirectToAction(nameof(Index));
        }
    }
}
