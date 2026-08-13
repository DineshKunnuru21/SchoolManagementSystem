using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace SchoolManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly SchoolManagementDbContext _context;
        public AccountController(SchoolManagementDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVeiwModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserName == model.UserName);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Credentials");
                return View(model);
            }
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "User is not active");
                return RedirectToAction("AccessDenied");
            }
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                ModelState.AddModelError("", "Invalid Password");
                return RedirectToAction("AccessDenied");
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role.RoleName)

            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

            if (user.Role.RoleName == "ADMIN")
            {
                // return Content("Welcome Admin");
                return RedirectToAction("AdminIndex", "Admin");
            }
            else if (user.Role.RoleName == "TEACHER")
            {
                // return Content("Welcome Teacher");
                return RedirectToAction("Index", "Teacher");
            }
            else if (user.Role.RoleName == "STUDENT")
            {
                //return Content("Welcome Student");
                return RedirectToAction("Index", "Student");
            }
            else
            {
                return Content("Invalid User");
                //return RedirectToAction("Login", "Account");
            }
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        //Write Logic for Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");

        }
    }
}
