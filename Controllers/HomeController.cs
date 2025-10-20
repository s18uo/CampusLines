using System.Diagnostics;
using CampusLines.DataBase;
using CampusLines.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusLines.Controllers
{
    public class HomeController(AppDbContext appDb) : Controller 
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
