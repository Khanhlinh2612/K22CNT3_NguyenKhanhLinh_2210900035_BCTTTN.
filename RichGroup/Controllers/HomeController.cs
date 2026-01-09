using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RichGroup.Models;

namespace RichGroup.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DuAn()
        {
            return View();
        }

        public IActionResult CoDong()
        {
            return View();
        }

        public IActionResult TinTuc()
        {
            return View();
        }

        public IActionResult Detail()
        {
            return View();
        }

        public IActionResult TuyenDung()
        {
            return View();
        }

        public IActionResult LienHe()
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
