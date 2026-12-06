using System.Security.Claims;
using CvBuilder.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Displays available CV templates with Free vs Premium lock indicators.
    [Authorize]
    public class TemplateController : Controller
    {
        private readonly ITemplateService _templateService;
        private readonly IUserTierService _userTierService;

        public TemplateController(ITemplateService templateService, IUserTierService userTierService)
        {
            _templateService = templateService;
            _userTierService = userTierService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var templates = await _templateService.GetAllAsync();

            ViewBag.IsPremium = await _userTierService.IsPremiumAsync(userId);
            return View(templates);
        }
    }
}
