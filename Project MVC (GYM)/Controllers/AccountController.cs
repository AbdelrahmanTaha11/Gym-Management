using GymManagement.BLL.ViewModels.AccountViewModel;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Project_MVC__GYM_.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signManger;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signManger, ILogger<AccountController> logger)
        {
            this.userManager = userManager;
            this.signManger = signManger;
            _logger = logger;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed, no user with email {Email}", model.Email);
                ModelState.AddModelError("InvalidLogin", "Invalid Email or Password.");
                return View(model);
            }

            var result = await signManger.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in: {Email}", model.Email);
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (result.IsLockedOut)
                _logger.LogWarning("Login blocked, account locked out: {Email}", model.Email);
            else
                _logger.LogWarning("Login failed, wrong password for {Email}", model.Email);

            ModelState.AddModelError("InvalidLogin", "Invalid Email or Password.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var name = User.Identity?.Name;
            await signManger.SignOutAsync();
            _logger.LogInformation("User logged out: {UserName}", name);
            return RedirectToAction(nameof(Login));
        }
    }
}