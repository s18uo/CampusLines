using CampusLines.DataBase;
using CampusLines.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CampusLines.Controllers
{
    public class DriverController(AppDbContext appDb,UserManager<IdentityUser> userManager,SignInManager<IdentityUser> signInManager)  : Controller
    {

        [HttpGet]
        public async Task<IActionResult> AddDriver()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return View(new DriverUserDTO());

            var driver = appDb.Drivers.FirstOrDefault(d => d.UserId == user.Id);


            if (driver != null)
                return RedirectToAction("DriverHome", "Driver");

            return View(new DriverUserDTO());
        }

        [HttpPost]
        public async Task<IActionResult> SaveDriver(DriverUserDTO dto)
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                var newUser = new IdentityUser
                {
                    UserName = dto.Name,
                    Email = dto.Email,
                    PhoneNumber = dto.Phone
                };

                var result = await userManager.CreateAsync(newUser, dto.Password);
                if (!result.Succeeded)
                {
                    foreach (var err in result.Errors)
                        ModelState.AddModelError("", err.Description);

                    return View("AddDriver", dto);
                }

                var newDriver = new Driver
                {
                    CarType = dto.CarType,
                    CarNumber = dto.CarNumber,
                    MaxCapacity = dto.MaxCapacity,
                    RemainingSeats = dto.MaxCapacity,
                    Area = dto.Area,
                    Note = dto.Note,
                    UserId = newUser.Id
                };

                appDb.Drivers.Add(newDriver);
                await appDb.SaveChangesAsync();


                return RedirectToAction("DriverHome", "Driver");
            }

            var existingDriver = appDb.Drivers.FirstOrDefault(d => d.UserId == user.Id);
            if (existingDriver == null)
            {
                var driver = new Driver
                {
                    CarType = dto.CarType,
                    CarNumber = dto.CarNumber,
                    MaxCapacity = dto.MaxCapacity,
                    RemainingSeats = dto.MaxCapacity,
                    Area = dto.Area,
                    Note = dto.Note,
                    UserId = user.Id
                };

                appDb.Drivers.Add(driver);
                await appDb.SaveChangesAsync();

                return RedirectToAction("DriverHome", "Driver");
            }

            return RedirectToAction("DriverHome", "Driver");
        }


        [HttpGet]
        public async Task<IActionResult> DriverHome()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var driver = appDb.Drivers
                .Include(d => d.Students)
                .FirstOrDefault(d => d.UserId == user.Id);

            if (driver == null)
                return RedirectToAction("AddDriver", "Driver"); 

            return View(driver);
        }

        [HttpGet]
        public async Task<IActionResult> DriverRoute()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var driver = appDb.Drivers.FirstOrDefault(d => d.UserId == user.Id);

            if (driver == null)
                return RedirectToAction("AddDriver", "Driver");

            return View(driver);
        }





        //[HttpPost]
        //public async Task<IActionResult> AddEditDriver(DriverUserDTO Driver)
        //{
        //    Driver driver = (Driver)Driver;
        //    driver.RemainingSeats = driver.MaxCapacity;
        //    IdentityUser user = new IdentityUser() { PhoneNumber = Driver.Phone, Email = Driver.Email, UserName = Driver.Name };
        //    await userManager.CreateAsync(user, Driver.Password);
        //    driver.UserId = user.Id;
        //    appDb.Drivers.Add(driver);
        //    await appDb.SaveChangesAsync();
        //    await signInManager.SignInAsync(user, isPersistent: false);
        //    return RedirectToAction("StudentHome", "Home");
        //}


    }
}
