using System.Diagnostics;
using BuiHuyThanh_231230904_de02.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuiHuyThanh_231230904_de02.Controllers
{
    public class BHTController : Controller
    {
        private readonly ILogger<BHTController> _logger;

        public BHTController(ILogger<BHTController> logger)
        {
            _logger = logger;
        }

        public IActionResult BHT()
        {
            return View();
        }

        public IActionResult BHTAbout()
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
