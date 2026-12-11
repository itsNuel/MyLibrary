using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MyLibrary.Models;
using MyLibrary.ViewModels;

namespace MyLibrary.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.UserName, model.Password, model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (returnUrl != null && Url.IsLocalUrl(returnUrl))
                {
                    return LocalRedirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            // Send the user to Google; Google will return them to ExternalLoginCallback.
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(
            string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                return ExternalLoginFailed("Google sign-in was cancelled or failed. Please try again.", returnUrl);
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                return ExternalLoginFailed("We could not read your Google sign-in. Please try again.", returnUrl);
            }

            // 1. This Google account is already linked to a MyLibrary account.
            var result = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }

            if (result.IsLockedOut)
            {
                return ExternalLoginFailed("This account is locked. Please try again later.", returnUrl);
            }

            // 2. Not linked yet: only link it to an existing account with the same email.
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrWhiteSpace(email))
            {
                return ExternalLoginFailed("Your Google account did not share an email address.", returnUrl);
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                return ExternalLoginFailed(
                    $"No MyLibrary account uses {email}. Log in with your username, " +
                    "add this email on My Profile, then try Google again.", returnUrl);
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return ExternalLoginFailed("This account is locked. Please try again later.", returnUrl);
            }

            var linkResult = await _userManager.AddLoginAsync(user, info);

            if (!linkResult.Succeeded)
            {
                return ExternalLoginFailed("We could not link your Google account. Please try again.", returnUrl);
            }

            await _signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
            return RedirectToLocal(returnUrl);
        }

        private IActionResult ExternalLoginFailed(string message, string? returnUrl)
        {
            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (returnUrl != null && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}