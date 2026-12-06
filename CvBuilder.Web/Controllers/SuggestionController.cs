using System.Security.Claims;
using CvBuilder.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: AJAX endpoints for local, offline CV text suggestions (Premium only).
    // Uses SuggestionService — NO external API calls.
    [Authorize]
    public class SuggestionController : Controller
    {
        private readonly ISuggestionService _suggestionService;
        private readonly IUserTierService _userTierService;

        public SuggestionController(ISuggestionService suggestionService, IUserTierService userTierService)
        {
            _suggestionService = suggestionService;
            _userTierService = userTierService;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateBullet(string jobTitle, string company)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // SaaS rule: Suggestions are Premium only
            if (!await _userTierService.IsPremiumAsync(userId))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = false,
                        requiresUpgrade = true,
                        redirectUrl = Url.Action("Index", "Pricing"),
                        message = "Suggestions are a Premium feature. Upgrade to unlock!"
                    });
                }

                TempData["Warning"] = "Suggestions are a Premium feature. Upgrade to unlock!";
                return RedirectToAction("Index", "Pricing");
            }

            var bullets = await _suggestionService.GenerateBulletPointsAsync(jobTitle, company);
            return Json(new { success = true, bullets });
        }

        [HttpPost]
        public async Task<IActionResult> GenerateSummary(string skills)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // SaaS rule: Suggestions are Premium only
            if (!await _userTierService.IsPremiumAsync(userId))
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new
                    {
                        success = false,
                        requiresUpgrade = true,
                        redirectUrl = Url.Action("Index", "Pricing"),
                        message = "Suggestions are a Premium feature. Upgrade to unlock!"
                    });
                }

                TempData["Warning"] = "Suggestions are a Premium feature. Upgrade to unlock!";
                return RedirectToAction("Index", "Pricing");
            }

            var skillList = (skills ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();

            var summary = await _suggestionService.GenerateSummaryAsync(skillList);
            return Json(new { success = true, summary });
        }
    }
}
