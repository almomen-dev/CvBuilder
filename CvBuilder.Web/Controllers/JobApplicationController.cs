using System.Security.Claims;
using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Manages Job Application tracking for the logged-in user.
    [Authorize]
    public class JobApplicationController : Controller
    {
        private readonly IJobApplicationService _jobApplicationService;
        private readonly ICvService _cvService;

        public JobApplicationController(
            IJobApplicationService jobApplicationService,
            ICvService cvService)
        {
            _jobApplicationService = jobApplicationService;
            _cvService = cvService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var applications = await _jobApplicationService.GetAllByUserAsync(userId);
            var userCvs = await _cvService.GetAllByUserAsync(userId);

            ViewBag.UserCvs = userCvs;
            return View(applications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobApplicationDto dto)
        {
            var userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                TempData["Warning"] = "Please fill in all required job application fields.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _jobApplicationService.CreateAsync(userId, dto);
                TempData["Success"] = "Job application added!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Warning"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, ApplicationStatus status)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _jobApplicationService.UpdateStatusAsync(id, userId, status);
                TempData["Success"] = "Application status updated.";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _jobApplicationService.DeleteAsync(id, userId);
                TempData["Success"] = "Application removed.";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
