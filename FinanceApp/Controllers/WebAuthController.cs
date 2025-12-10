using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using FinanceApp.Models;
using FinanceApp.Auth;
using FinanceApp.Services;

namespace FinanceApp.Controllers
{
    public class WebAuthController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly CategoryService _categoryService;

        public WebAuthController(UserManager<User> userManager, SignInManager<User> signInManager, ApplicationDbContext context, CategoryService categoryService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _categoryService = categoryService;
        }

        [HttpGet("/login")]
        public IActionResult Login() => View();

        [HttpPost("/login")]
        public async Task<IActionResult> Login([FromForm] string usernameOrEmail, [FromForm] string password)
        {
            User user = null!;

            if (usernameOrEmail.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(usernameOrEmail);
            }
            else
            {
                user = await _userManager.FindByNameAsync(usernameOrEmail);
            }

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: false);
            
            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet("/register")]
        public IActionResult Register() => View();

        [HttpPost("/register")]
        public async Task<IActionResult> Register([FromForm] string userName, [FromForm] string email, 
            [FromForm] string displayName, [FromForm] string currency, [FromForm] string password)
        {
            var existingUser = await _userManager.FindByNameAsync(userName)
                             ?? await _userManager.FindByEmailAsync(email);
            
            if (existingUser != null)
            {
                ViewBag.Error = "User with same username or email already exists.";
                return View();
            }

            var user = new User
            {
                UserName = userName,
                Email = email,
                DisplayName = displayName,
                Currency = currency ?? "BGN",
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
                return View();
            }

            // Create default categories for new user
            await _categoryService.CreateDefaultCategoriesAsync(user.Id);

            await _signInManager.SignInAsync(user, isPersistent: true);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet("/logout")]
        [HttpPost("/logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
