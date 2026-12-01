using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVSLuis.Models;

namespace MVSLuis.Controllers
using Microsoft.AspNetCore.Mvc;
using MVC_AppDevAct.Models;
using System.Diagnostics;

namespace MVC_AppDevAct.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Luis()
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Privacy()
        public IActionResult Cuevas()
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
