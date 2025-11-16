using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WebApplication2.Models;
using WebApplication2.ViewModels;
using System.Threading.Tasks;

namespace WebApplication2.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ------------------ REGISTER ------------------
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "An account with this email already exists.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                EmailConfirmed = true // ✅ no email verification on register
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Registration successful! Please log in.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // ------------------ LOGIN ------------------
        [HttpGet]
        public IActionResult Login()
        {
            // ✅ Pass success messages (like password changed, registration success)
            if (TempData.ContainsKey("SuccessMessage"))
                ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "No account found with that email.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        // ------------------ LOGOUT ------------------
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // ------------------ FORGOT PASSWORD ------------------
        [HttpGet]
        public IActionResult VerifyEmail() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "No account found with that email.");
                return View(model);
            }

            // ✅ Generate email verification token for password reset
            var token = await _userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultProvider, "EmailVerification");
            var verificationLink = Url.Action("ConfirmEmailForPasswordReset", "Account",
                new { email = user.Email, token = token }, Request.Scheme);

            // In production, send via email. For now, show link on page.
            ViewBag.Message = "Verification link generated. (This would normally be emailed.)";
            ViewBag.Link = verificationLink;

            return View("EmailVerification");
        }

        // ------------------ CONFIRM EMAIL FOR PASSWORD RESET ------------------
        [HttpGet]
        public async Task<IActionResult> ConfirmEmailForPasswordReset(string email, string token)
        {
            if (email == null || token == null)
                return RedirectToAction("Login");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return RedirectToAction("Login");

            // ✅ Validate token before showing reset password page
            var isValid = await _userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultProvider, "EmailVerification", token);

            if (!isValid)
            {
                ViewBag.Message = "Invalid or expired verification link.";
                return View("EmailVerification");
            }

            // ✅ Redirect to ChangePassword with reset token
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            return RedirectToAction("ChangePassword", new { email = user.Email, token = resetToken });
        }

        // ------------------ CHANGE PASSWORD ------------------
        [HttpGet]
        public IActionResult ChangePassword(string email, string token)
        {
            return View(new ChangePasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                // ✅ Ensure the email is confirmed after reset
                if (!user.EmailConfirmed)
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                }

                TempData["SuccessMessage"] = "Password changed successfully. Please log in.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }
    }
}
