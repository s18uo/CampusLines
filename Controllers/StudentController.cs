using CampusLines.DataBase;
using CampusLines.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusLines.Controllers
{
    public class StudentController (AppDbContext appDb, UserManager<IdentityUser> userManager,SignInManager<IdentityUser> signInManager) : Controller
    {
        public async Task<ActionResult> StudentHome()
        {
            var user = await userManager.GetUserAsync(User);
            var student = appDb.Students.FirstOrDefault(s => s.UserId == user.Id);

            ViewBag.StudentId = student?.ID;

            // نعرض قائمة السائقين
            var drivers = appDb.Drivers
                    .Where(d => d.RemainingSeats > 0)
                    .ToList(); return View(drivers);
        }

        public async Task<IActionResult> StudentRoute(int? id)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var student = appDb.Students
                .Include(s => s.Driver)
                .ThenInclude(d => d.User)
                .FirstOrDefault(s => s.UserId == user.Id);

            if (student == null)
                return RedirectToAction("Login", "Account");

            if (student.Driver != null && id == null)
                return View(student.Driver);

            if (id != null)
            {
                var driver = appDb.Drivers
                            .Include(d => d.User)
                            .Include(d => d.Students)   
                            .FirstOrDefault(d => d.ID == id);


                if (driver == null)
                    return NotFound();

                return View(driver);
            }

            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(int driverId)  
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var student = appDb.Students.FirstOrDefault(s => s.UserId == user.Id);
            if (student == null)
                return RedirectToAction("StudentHome");

            if (student.DriverId != null)
                return RedirectToAction("StudentRoute");

            var driver = appDb.Drivers.FirstOrDefault(d => d.ID == driverId && d.RemainingSeats > 0);
            if (driver == null)
                return RedirectToAction("StudentRoute");

            student.DriverId = driver.ID;
            driver.RemainingSeats--;

            await appDb.SaveChangesAsync();

            return RedirectToAction("StudentRoute");
        }

        [HttpPost]
        public async Task<IActionResult> Unsubscribe()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var student = appDb.Students
                .Include(s => s.Driver)
                .FirstOrDefault(s => s.UserId == user.Id);

            if (student?.Driver == null)
                return RedirectToAction("StudentRoute");

            student.Driver.RemainingSeats++;
            student.DriverId = null;

            await appDb.SaveChangesAsync();

            return RedirectToAction("StudentRoute");
        }




        [HttpGet]
        public async Task<IActionResult> AddEditStudent()
        {

            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");


            var student = appDb.Students.FirstOrDefault(s => s.UserId == user.Id);


            if (student == null)
                return View(new StudentUserDTO());


            var dto = new StudentUserDTO
            {
                Id = student.ID,
                Name = student.Name,
                Email = student.Email,
                Phone = student.Phone,
                Area = student.Area,
                Note = student.Note
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> SaveStudent(StudentUserDTO dto)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var student = appDb.Students.FirstOrDefault(s => s.UserId == user.Id);

            if (student != null)
            {
                student.Name = dto.Name;
                student.Email = dto.Email;
                student.Phone = dto.Phone;
                student.Area = dto.Area;
                student.Note = dto.Note;

                await appDb.SaveChangesAsync();
                return RedirectToAction("StudentHome", "Student");
            }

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

                return View("AddEditStudent", dto);
            }

            var newStudent = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Area = dto.Area,
                Note = dto.Note,
                UserId = newUser.Id
            };

            appDb.Students.Add(newStudent);
            await appDb.SaveChangesAsync();

            await signInManager.SignInAsync(newUser, isPersistent: false);
            return RedirectToAction("StudentHome", "Student");
        }

    }

}

