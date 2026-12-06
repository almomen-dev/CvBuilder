using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Infrastructure.Data;
using CvBuilder.Infrastructure.Identity;
using CvBuilder.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Admin area restricted to users in the "Admin" role.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITemplateService _templateService;
        private readonly CvBuilderDbContext _dbContext;

        public AdminController(UserManager<ApplicationUser> userManager, ITemplateService templateService, CvBuilderDbContext dbContext)
        {
            _userManager = userManager;
            _templateService = templateService;
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Dashboard() => RedirectToAction("Dashboard", "Home");

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            // Map entities to ViewModel (never return Domain Entities to Views)
            var entities = await _userManager.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
            var currentUserId = _userManager.GetUserId(User);
            var users = new List<AdminUserItemViewModel>(entities.Count);
            foreach (var user in entities)
            {
                users.Add(new AdminUserItemViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    IsPremium = user.IsPremium,
                    IsAdmin = await _userManager.IsInRoleAsync(user, "Admin"),
                    IsSuspended = user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow,
                    IsCurrentUser = user.Id == currentUserId,
                    CreatedAt = user.CreatedAt
                });
            }

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAdminRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Warning"] = "You cannot change your own administrator role.";
                return RedirectToAction(nameof(Users));
            }

            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            if (isAdmin)
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    TempData["Warning"] = "The last administrator cannot be demoted.";
                    return RedirectToAction(nameof(Users));
                }

                if (!await _userManager.IsInRoleAsync(user, "User"))
                {
                    var addUserRole = await _userManager.AddToRoleAsync(user, "User");
                    if (!addUserRole.Succeeded) return IdentityError(addUserRole);
                }

                var removeAdminRole = await _userManager.RemoveFromRoleAsync(user, "Admin");
                if (!removeAdminRole.Succeeded) return IdentityError(removeAdminRole);
                TempData["Success"] = $"{user.FullName} is now a standard user.";
            }
            else
            {
                var addAdminRole = await _userManager.AddToRoleAsync(user, "Admin");
                if (!addAdminRole.Succeeded) return IdentityError(addAdminRole);
                if (await _userManager.IsInRoleAsync(user, "User"))
                {
                    var removeUserRole = await _userManager.RemoveFromRoleAsync(user, "User");
                    if (!removeUserRole.Succeeded) return IdentityError(removeUserRole);
                }
                TempData["Success"] = $"{user.FullName} is now an administrator.";
            }

            await _userManager.UpdateSecurityStampAsync(user);
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSuspension(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Warning"] = "You cannot suspend your own account.";
                return RedirectToAction(nameof(Users));
            }

            var isSuspended = user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow;
            if (!isSuspended && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                var activeAdmins = admins.Count(a => a.LockoutEnd == null || a.LockoutEnd <= DateTimeOffset.UtcNow);
                if (activeAdmins <= 1)
                {
                    TempData["Warning"] = "The last active administrator cannot be suspended.";
                    return RedirectToAction(nameof(Users));
                }
            }

            var lockoutEnabled = await _userManager.SetLockoutEnabledAsync(user, true);
            if (!lockoutEnabled.Succeeded) return IdentityError(lockoutEnabled);
            var lockoutResult = await _userManager.SetLockoutEndDateAsync(
                user,
                isSuspended ? null : DateTimeOffset.UtcNow.AddYears(100));
            if (!lockoutResult.Succeeded) return IdentityError(lockoutResult);

            await _userManager.UpdateSecurityStampAsync(user);
            TempData["Success"] = isSuspended
                ? $"Access restored for {user.FullName}."
                : $"{user.FullName} is suspended and can no longer sign in.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Warning"] = "You cannot delete your own administrator account.";
                return RedirectToAction(nameof(Users));
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    TempData["Warning"] = "The last administrator cannot be deleted.";
                    return RedirectToAction(nameof(Users));
                }
            }

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            var applications = _dbContext.JobApplications.Where(application => application.UserId == user.Id);
            _dbContext.JobApplications.RemoveRange(applications);
            await _dbContext.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                return IdentityError(result);
            }

            await transaction.CommitAsync();
            TempData["Success"] = $"{user.FullName}'s account and associated data were deleted.";
            return RedirectToAction(nameof(Users));
        }

        private IActionResult IdentityError(IdentityResult result)
        {
            TempData["Warning"] = string.Join(" ", result.Errors.Select(error => error.Description));
            return RedirectToAction(nameof(Users));
        }

        [HttpGet]
        public async Task<IActionResult> Templates()
        {
            var templates = await _templateService.GetAllAsync();
            return View(templates);
        }
    }
}
