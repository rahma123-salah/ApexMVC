using Azure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Apex.Core.Domain.Users;
using Apex.Web.Infrastructure;
using System.Reflection.PortableExecutable;
using Microsoft.AspNetCore.Authorization;
using Apex.Core.Infrastructure;
using Apex.Core.Services.Users;
using Apex.Web.ViewModel.User;
namespace Apex.Web.Controllers
{
    [AllowAnonymous]

    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<User> userManager,
          SignInManager<User> signInManager,
          IUserService userService,
          ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _userService = userService;
            _logger = logger;

        }
 
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:Uri parameters should not be strings", Justification = "<Pending>")]
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            // If user is already authenticated, redirect to Home
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:Uri parameters should not be strings", Justification = "<Pending>")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "<Pending>")]

        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                // Find user by email
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null && user.IsActive)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName,
                        model.Password,
                        model.RememberMe,
                        lockoutOnFailure: true);

                    if (result.Succeeded)
                    {
                        // Redirect to returnUrl or Home
                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Home");
                    }

                    if (result.IsLockedOut)
                    {
                        ModelState.AddModelError(string.Empty, "Account is locked out. Please try again later.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    }
                }
                else if (user != null && !user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "Your account has been deactivated.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }

            return View(model);
        }
        
     
        [Authorize]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:Uri parameters should not be strings", Justification = "<Pending>")]
        public IActionResult ChangeDefaultPwd(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:Uri parameters should not be strings", Justification = "<Pending>")]
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeDefaultPwd(
           ChangePasswordViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
            var result = await _userManager.ChangePasswordAsync(user,
                model.CurrentPassword, model.NewPassword).ConfigureAwait(false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Wrong Password".Localized());
                return View();
            }
            user.ChangedDefPwd = true;
            await _userManager.UpdateAsync(user).ConfigureAwait(false);

            return RedirectToAction("Index", "Dashboard");
        }
        [AllowAnonymous]
        public IActionResult AccessDenied(string returnUrl)
        {
            return View();
        }
    

        [AllowAnonymous]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:Uri parameters should not be strings", Justification = "<Pending>")]
        public IActionResult ForgetPassword(int flage = 0)
        {
            if (flage == 1)
                ViewBag.showMessage = "1";
            return View();
        }


        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            ViewBag.code = code;
            return code == null ? View("Error") : View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "email is not found");
                return View();
            }
            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            ModelState.AddModelError("", "Wrong Password".Localized());
            return View();

        }
        [AllowAnonymous]
        public async Task<IActionResult> SetLanguage(string langtag, string returnUrl, string usercode)
        {
            string lang = langtag?.ToLowerInvariant();
            if (lang != null && new[] { "ar", "en" }.Contains(langtag))
            {
                Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(
                        new RequestCulture(lang.ToFullCultureName())),
                    new CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddYears(1)
                    });
            }
            else
            {
                Response.Cookies.Delete(CookieRequestCultureProvider.DefaultCookieName);
                lang = null;
            }
            if (User?.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
                user.Language = lang;
                await _userManager.UpdateAsync(user).ConfigureAwait(false);
            }
            // Redirect user agent as approp.
            if (usercode != null)
                return Redirect(returnUrl + "?user=" + usercode);
            else
                return Redirect(returnUrl); //RedirectToLocal(returnUrl ?? "/");
        }


        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var user = await _userManager.GetUserAsync(User).ConfigureAwait(false);
            var result = await _userManager.ChangePasswordAsync(user, viewModel.CurrentPassword, viewModel.NewPassword)
                .ConfigureAwait(false);
            if (result.Succeeded)
            {
                user.ChangedDefPwd = true;
                await _userManager.UpdateAsync(user).ConfigureAwait(false);
                return Ok(new { Type = "success", Message = "" });
            }
            else
                return BadRequest(new { Type = "fail", Message = "Wrong Password".Localized() });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }


        //private async Task<string> UploadedFile(IFormFile file)
        //{
        //    string uniqueFileName = null;

        //    if (file != null)
        //    {
        //        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "logoImage");
        //        uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
        //        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
        //        using (var fileStream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await file.CopyToAsync(fileStream);
        //        }
        //    }
        //    return uniqueFileName;
        //}
        private IActionResult RedirectToLocal(string returnUrl)
           => RedirectToAction(nameof(AccessDenied), new { returnUrl });

    }
}
