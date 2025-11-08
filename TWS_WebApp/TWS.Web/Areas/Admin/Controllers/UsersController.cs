using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Areas.Admin.ViewModels;
using TWS.Web.Models;
using TWS.Web.Services;

namespace TWS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IHtmlSanitizerService _sanitizer;

        public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IHtmlSanitizerService sanitizer)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _sanitizer = sanitizer;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var user = new ApplicationUser
            {
                UserName = vm.UserName,
                Email = vm.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.ToListAsync();

            var vm = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                SelectedRoles = userRoles.ToList(),
                AvailableRoles = allRoles.Select(r => r.Name!).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null) return NotFound();

            user.Email = vm.Email;
            user.UserName = vm.UserName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
                
                // Reload roles for view
                var userRoles = await _userManager.GetRolesAsync(user);
                var allRoles = await _roleManager.Roles.ToListAsync();
                vm.SelectedRoles = userRoles.ToList();
                vm.AvailableRoles = allRoles.Select(r => r.Name!).ToList();
                
                return View(vm);
            }

            if (!string.IsNullOrEmpty(vm.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);
                if (!passwordResult.Succeeded)
                {
                    foreach (var error in passwordResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    
                    // Reload roles for view
                    var userRoles = await _userManager.GetRolesAsync(user);
                    var allRoles = await _roleManager.Roles.ToListAsync();
                    vm.SelectedRoles = userRoles.ToList();
                    vm.AvailableRoles = allRoles.Select(r => r.Name!).ToList();
                    
                    return View(vm);
                }
            }

            // Update roles
            var currentRoles = await _userManager.GetRolesAsync(user);
            var rolesToAdd = vm.SelectedRoles?.Except(currentRoles) ?? Enumerable.Empty<string>();
            var rolesToRemove = currentRoles.Except(vm.SelectedRoles ?? Enumerable.Empty<string>());

            await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            await _userManager.AddToRolesAsync(user, rolesToAdd);

            TempData["Success"] = "User updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}