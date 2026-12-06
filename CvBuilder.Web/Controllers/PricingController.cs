using System.Security.Claims;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Displays Free vs Premium plans and handles the simulated SaaS upgrade.
    [Authorize]
    public class PricingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserTierService _userTierService;

        public PricingController(UserManager<ApplicationUser> userManager, IUserTierService userTierService)
        {
            _userManager = userManager;
            _userTierService = userTierService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            ViewBag.IsPremium = await _userTierService.IsPremiumAsync(userId);
            return View();
        }

        // Fake upgrade for local demo: sets IsPremium = true on the logged-in user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upgrade()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            user.IsPremium = true;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Congratulations! Your account has been upgraded to Premium (all templates, unlimited CVs, ATS & Suggestions unlocked).";
            return RedirectToAction("Index", "Cv");
        }
    }
}
