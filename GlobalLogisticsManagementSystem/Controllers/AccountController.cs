using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GlobalLogisticsManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IClientRepository _clients;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IClientRepository clients,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _clients = clients;
            _logger = logger;
        }

        // LOGIN 

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(viewModel);

            var result = await _signInManager.PasswordSignInAsync(
                viewModel.Email,
                viewModel.Password,
                viewModel.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(viewModel.Email);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "LogisticsManager"))
                        return RedirectToAction("Index", "Contracts");

                    if (await _userManager.IsInRoleAsync(user, "Client"))
                        return RedirectToAction("MyContracts", "Contracts");
                }
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Account locked after too many failed attempts. Try again in 5 minutes.");
                return View(viewModel);
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(viewModel);
        }

        // LOGOUT

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // CLIENT SELF REGISTRATION 
        // Allow anyone can reach this page to register as a client

        [HttpGet, AllowAnonymous]
        public IActionResult RegisterClient() => View();

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterClient(RegisterClientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = new Client
            {
                Name = model.FullName,
                Region = model.Region,          
                ContactDetails = model.ContactDetails   
            };

            await _clients.AddAsync(client);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                ClientId = client.Id,   // links this login to the Client row
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {

                await _userManager.AddToRoleAsync(user, "Client");


                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("MyContracts", "Contracts");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }



        [HttpGet, AllowAnonymous]
        public IActionResult Forbidden() => View();
    }
}
