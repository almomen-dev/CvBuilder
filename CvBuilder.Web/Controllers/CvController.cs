using System.Security.Claims;
using CvBuilder.Application.DTOs;
using CvBuilder.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Thin controller for managing CVs. Business rules live in CvService.
    [Authorize]
    public class CvController : Controller
    {
        private readonly ICvService _cvService;
        private readonly ITemplateService _templateService;
        private readonly IPdfService _pdfService;
        private readonly IUserTierService _userTierService;

        public CvController(
            ICvService cvService,
            ITemplateService templateService,
            IPdfService pdfService,
            IUserTierService userTierService)
        {
            _cvService = cvService;
            _templateService = templateService;
            _pdfService = pdfService;
            _userTierService = userTierService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var cvs = await _cvService.GetAllByUserAsync(userId);

            ViewBag.IsPremium = await _userTierService.IsPremiumAsync(userId);
            ViewBag.CanCreateMore = await _userTierService.CanCreateMoreCvsAsync(userId);

            return View(cvs);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? templateId = null)
        {
            var userId = GetCurrentUserId();

            // SaaS rule: Free users can only create 1 CV -> redirect to Pricing
            if (!await _userTierService.CanCreateMoreCvsAsync(userId))
            {
                TempData["Warning"] = "Free plan allows only 1 CV. Upgrade to Premium to create unlimited CVs.";
                return RedirectToAction("Index", "Pricing");
            }

            var templates = await _templateService.GetAllAsync();
            var isPremium = await _userTierService.IsPremiumAsync(userId);
            ViewBag.Templates = templates;
            ViewBag.IsPremium = isPremium;

            var selectedTemplate = templates.FirstOrDefault(t => t.Id == templateId && (!t.IsPremium || isPremium))
                ?? templates.FirstOrDefault(t => !t.IsPremium)
                ?? templates.FirstOrDefault();
            return View(new CreateCvDto { TemplateId = selectedTemplate?.Id ?? 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCvDto dto)
        {
            var userId = GetCurrentUserId();

            if (!ModelState.IsValid)
            {
                ViewBag.Templates = await _templateService.GetAllAsync();
                ViewBag.IsPremium = await _userTierService.IsPremiumAsync(userId);
                return View(dto);
            }

            try
            {
                var created = await _cvService.CreateAsync(userId, dto);
                TempData["Success"] = "Your CV draft is ready. Continue through the guided steps; your changes save automatically.";
                return RedirectToAction(nameof(Edit), new { id = created.Id });
            }
            catch (InvalidOperationException ex)
            {
                // Redirect Free users to Pricing if they hit a tier limit
                TempData["Warning"] = ex.Message;
                return RedirectToAction("Index", "Pricing");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            var cv = await _cvService.GetByIdAsync(id, userId);
            if (cv == null)
            {
                return NotFound();
            }

            ViewBag.Templates = await _templateService.GetAllAsync();
            ViewBag.IsPremium = await _userTierService.IsPremiumAsync(userId);

            return View(cv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CvDto dto, bool finishPreview = false, bool autoSave = false)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _cvService.UpdateAsync(userId, dto);
                if (autoSave)
                {
                    return Json(new { saved = true });
                }

                TempData["Success"] = "CV saved successfully!";
                if (finishPreview)
                {
                    return RedirectToAction(nameof(Preview), new { id = dto.Id });
                }

                return RedirectToAction(nameof(Edit), new { id = dto.Id });
            }
            catch (InvalidOperationException ex)
            {
                if (autoSave)
                {
                    return BadRequest(new { message = ex.Message });
                }

                TempData["Warning"] = ex.Message;
                return RedirectToAction("Index", "Pricing");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Preview(int id, bool embedded = false)
        {
            var userId = GetCurrentUserId();
            var cv = await _cvService.GetByIdAsync(id, userId);
            if (cv == null)
            {
                return NotFound();
            }

            ViewBag.Embedded = embedded;
            return View(cv);
        }

        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var userId = GetCurrentUserId();
            var cv = await _cvService.GetByIdAsync(id, userId);
            if (cv == null)
            {
                return NotFound();
            }

            var pdfBytes = await _pdfService.GeneratePdfAsync(cv);
            var safeTitle = string.Concat(cv.Title.Split(Path.GetInvalidFileNameChars())).Trim();
            if (string.IsNullOrWhiteSpace(safeTitle)) safeTitle = "MyCV";

            return File(pdfBytes, "application/pdf", $"{safeTitle}.pdf");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duplicate(int id)
        {
            var userId = GetCurrentUserId();

            try
            {
                var copy = await _cvService.DuplicateAsync(id, userId);
                TempData["Success"] = "CV duplicated successfully!";
                return RedirectToAction(nameof(Edit), new { id = copy.Id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Warning"] = ex.Message;
                return RedirectToAction("Index", "Pricing");
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _cvService.DeleteAsync(id, userId);
                TempData["Success"] = "CV deleted.";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // Publicly accessible share link (no login required)
        [AllowAnonymous]
        [HttpGet("/cv/public/{slug}")]
        public async Task<IActionResult> Public(string slug)
        {
            var cv = await _cvService.GetPublicCvAsync(slug);
            if (cv == null)
            {
                return NotFound();
            }

            return View(cv);
        }
    }
}
