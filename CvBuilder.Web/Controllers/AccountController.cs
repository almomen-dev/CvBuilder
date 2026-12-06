using CvBuilder.Application.Interfaces;
using CvBuilder.Domain.Entities;
using CvBuilder.Infrastructure.Identity;
using CvBuilder.Web.Models;
using CvBuilder.Web.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CvBuilder.Web.Controllers
{
    // Step 4: Handles User Registration, Login, Logout, and Profile display.
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ICvService _cvService;
        private readonly IWebHostEnvironment _environment;
        private readonly IAccountEmailSender _emailSender;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ICvService cvService,
            IWebHostEnvironment environment,
            IAccountEmailSender emailSender,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _cvService = cvService;
            _environment = environment;
            _emailSender = emailSender;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Dashboard", "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Step 1: Create new ApplicationUser (starts on Free plan by default)
            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                IsPremium = false,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // Step 2: Assign default "User" role and sign them in
                await _userManager.AddToRoleAsync(user, "User");
                await _signInManager.SignInAsync(user, isPersistent: false);

                TempData["Success"] = "Welcome to CV Builder! You are on the Free plan (1 CV, Free templates).";
                return RedirectToAction("Dashboard", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Dashboard", "Home");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email.Trim(),
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Dashboard", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var cvs = await _cvService.GetAllByUserAsync(user.Id);

            // Never pass ApplicationUser entity to the View — map to ProfileViewModel
            var viewModel = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                IsPremium = user.IsPremium,
                CreatedAt = user.CreatedAt,
                CvCount = cvs.Count,
                PhotoUrl = GetProfilePhotoUrl(user.Id)
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(4 * 1024 * 1024)]
        public async Task<IActionResult> UpdateProfile(EditProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            if (!ModelState.IsValid)
            {
                TempData["Warning"] = "Please enter a valid name.";
                return RedirectToAction(nameof(Profile));
            }

            if (model.Photo is { Length: > 0 } && !await IsSupportedImageAsync(model.Photo))
            {
                TempData["Warning"] = "Upload a PNG, JPEG, GIF, or WebP image smaller than 3 MB.";
                return RedirectToAction(nameof(Profile));
            }

            user.FullName = model.FullName.Trim();
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["Warning"] = string.Join(" ", updateResult.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Profile));
            }

            try
            {
                var photoPath = GetProfilePhotoPath(user.Id);
                if (model.RemovePhoto)
                {
                    if (System.IO.File.Exists(photoPath)) System.IO.File.Delete(photoPath);
                }
                else if (model.Photo is { Length: > 0 })
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(photoPath)!);
                    await using var stream = new FileStream(photoPath, FileMode.Create, FileAccess.Write, FileShare.None);
                    await model.Photo.CopyToAsync(stream);
                }
            }
            catch (IOException exception)
            {
                _logger.LogError(exception, "Unable to update profile photo for user {UserId}.", user.Id);
                TempData["Warning"] = "Your name was saved, but the profile photo could not be updated.";
                await _signInManager.RefreshSignInAsync(user);
                return RedirectToAction(nameof(Profile));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Your profile has been updated.";
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Warning"] = "Enter your current password and a matching new password (at least 6 characters).";
                return RedirectToAction(nameof(Profile));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                TempData["Warning"] = string.Join(" ", result.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Profile));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Your password has been changed.";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (!_emailSender.IsConfigured)
            {
                ModelState.AddModelError(string.Empty, "Password reset email is not configured. Please contact the site administrator.");
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
                var resetUrl = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, token = encodedToken }, Request.Scheme);
                try
                {
                    await _emailSender.SendPasswordResetAsync(user.Email!, resetUrl!);
                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, "Unable to send a password reset email.");
                }
            }

            return View("ForgotPasswordConfirmation");
        }

        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token)) return BadRequest();
            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null) return RedirectToAction(nameof(ResetPasswordConfirmation));

            try
            {
                var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
                var result = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (result.Succeeded) return RedirectToAction(nameof(ResetPasswordConfirmation));
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            }
            catch (FormatException)
            {
                ModelState.AddModelError(string.Empty, "This reset link is invalid or has expired. Request a new one.");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation() => View();

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ProfilePhoto()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            var path = GetProfilePhotoPath(user.Id);
            if (!System.IO.File.Exists(path)) return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            var contentType = GetImageContentType(bytes);
            if (contentType == null) return NotFound();
            Response.Headers["Cache-Control"] = "private, max-age=3600";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return File(bytes, contentType);
        }

        private string GetProfilePhotoPath(string userId) => Path.Combine(_environment.ContentRootPath, "App_Data", "ProfilePhotos", $"{userId}.image");

        private string? GetProfilePhotoUrl(string userId)
        {
            var path = GetProfilePhotoPath(userId);
            return System.IO.File.Exists(path)
                ? Url.Action(nameof(ProfilePhoto), "Account", new { v = System.IO.File.GetLastWriteTimeUtc(path).Ticks })
                : null;
        }

        private static async Task<bool> IsSupportedImageAsync(IFormFile file)
        {
            if (file.Length > 3 * 1024 * 1024) return false;
            var header = new byte[Math.Min(12, (int)file.Length)];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAsync(header);
            if (read < 6) return false;
            return GetImageContentType(header) != null;
        }

        private static string? GetImageContentType(byte[] bytes)
        {
            if (bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return "image/png";
            if (bytes.Length >= 3 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255) return "image/jpeg";
            if (bytes.Length >= 6 && (Encoding.ASCII.GetString(bytes, 0, 6) is "GIF87a" or "GIF89a")) return "image/gif";
            if (bytes.Length >= 12 && Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF" && Encoding.ASCII.GetString(bytes, 8, 4) == "WEBP") return "image/webp";
            return null;
        }
    }
}
