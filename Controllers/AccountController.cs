using CampusLines.DataBase;
using CampusLines.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusLines.Controllers
{
    public class AccountController(AppDbContext appDb, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager) : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
           return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var result = await signInManager.PasswordSignInAsync(user, model.Password, false, false);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var student = await appDb.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
            if (student != null)
                return RedirectToAction("StudentHome", "Student");

            var driver = await appDb.Drivers.FirstOrDefaultAsync(d => d.UserId == user.Id);
            if (driver != null)
                return RedirectToAction("DriverHome", "Driver");

            await signInManager.SignOutAsync();
            ModelState.AddModelError("", "This account is not linked to a student or driver profile.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

    }
}
