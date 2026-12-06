using System.Diagnostics;
using System.Security.Claims;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Enums;
using CvBuilder.Infrastructure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CvBuilder.Web.Models;

namespace CvBuilder.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICvService _cvService;
    private readonly IJobApplicationService _jobApplicationService;
    private readonly ITemplateService _templateService;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(
        ILogger<HomeController> logger,
        ICvService cvService,
        IJobApplicationService jobApplicationService,
        ITemplateService templateService,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _cvService = cvService;
        _jobApplicationService = jobApplicationService;
        _templateService = templateService;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(Dashboard));

        return View();
    }

    // Public marketing page remains available even after sign-in.
    public IActionResult Landing() => View("Index");

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var cvs = await _cvService.GetAllByUserAsync(userId);
        var applications = await _jobApplicationService.GetAllByUserAsync(userId);
        AdminDashboardViewModel? adminOverview = null;
        if (User.IsInRole("Admin"))
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var premiumUsers = await _userManager.Users.CountAsync(account => account.IsPremium);
            var templates = await _templateService.GetAllAsync();
            adminOverview = new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                PremiumUsers = premiumUsers,
                FreeUsers = totalUsers - premiumUsers,
                TotalTemplates = templates.Count
            };
        }

        var dashboard = new DashboardViewModel
        {
            FullName = user?.FullName ?? User.Identity?.Name ?? "there",
            IsPremium = user?.IsPremium ?? false,
            Cvs = cvs.OrderByDescending(cv => cv.UpdatedAt).ToList(),
            RecentApplications = applications.OrderByDescending(app => app.AppliedDate).Take(5).ToList(),
            ApplicationCount = applications.Count,
            InterviewCount = applications.Count(app => app.Status == ApplicationStatus.Interview),
            OfferCount = applications.Count(app => app.Status == ApplicationStatus.Offer),
            AdminOverview = adminOverview
        };

        return View(dashboard);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
