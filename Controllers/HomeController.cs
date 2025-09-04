using Day03Lab.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Day03Lab.Controllers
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
            var products = new List<string>
    {
        "N?i c?m ?i?n cao t?n Nagakawa NAG0102",
        "N?i c?m ?i?n cao t?n Nagakawa NAG0103",
        "N?i c?m ?i?n cao t?n Nagakawa NAG0104"
    };
            return View(products);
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
