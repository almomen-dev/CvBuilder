using System.Security.Claims;
using CvBuilder.Application.Interfaces;
using CvBuilder.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Premium-only ATS Keyword Checker controller.
    [Authorize]
    public class AtsController : Controller
    {
        private readonly IAtsService _atsService;
        private readonly ICvService _cvService;
        private readonly IUserTierService _userTierService;

        public AtsController(
            IAtsService atsService,
            ICvService cvService,
            IUserTierService userTierService)
        {
            _atsService = atsService;
            _cvService = cvService;
            _userTierService = userTierService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> Check(int? cvId = null)
        {
            var userId = GetCurrentUserId();

            // SaaS rule: ATS Checker is Premium only -> redirect to /Pricing if Free
            if (!await _userTierService.IsPremiumAsync(userId))
            {
                TempData["Warning"] = "ATS Keyword Checker is a Premium feature. Upgrade to unlock it!";
                return RedirectToAction("Index", "Pricing");
            }

            var cvs = await _cvService.GetAllByUserAsync(userId);
            var viewModel = new AtsCheckViewModel
            {
                SelectedCvId = cvId ?? cvs.FirstOrDefault()?.Id ?? 0,
                AvailableCvs = cvs
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Check(AtsCheckViewModel model)
        {
            var userId = GetCurrentUserId();

            // SaaS rule: ATS Checker is Premium only -> redirect to /Pricing if Free
            if (!await _userTierService.IsPremiumAsync(userId))
            {
                TempData["Warning"] = "ATS Keyword Checker is a Premium feature. Upgrade to unlock it!";
                return RedirectToAction("Index", "Pricing");
            }

            var cvs = await _cvService.GetAllByUserAsync(userId);
            model.AvailableCvs = cvs;

            var cv = await _cvService.GetByIdAsync(model.SelectedCvId, userId);
            if (cv == null)
            {
                ModelState.AddModelError(string.Empty, "Please select one of your CVs.");
                return View(model);
            }

            model.Result = await _atsService.AnalyzeAsync(cv, model.JobDescription);
            return View(model);
        }
    }
}
