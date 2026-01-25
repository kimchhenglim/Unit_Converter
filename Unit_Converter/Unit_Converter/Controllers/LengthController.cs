using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Unit_Converter.Helpers;
using Unit_Converter.Models;

namespace Unit_Converter.Controllers
{
    public class LengthController : Controller
    {
        private readonly ILogger<LengthController> _logger;

        public LengthController(ILogger<LengthController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(new LengthViewModel());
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

        [HttpPost]
        public IActionResult Result(LengthViewModel data)
        {
            ViewData["FromAmount"] = data.Amount;
            ViewData["ToAmount"] = LengthConverter.Convert(data.Amount, data.FromUnit, data.ToUnit);
            ViewData["FromUnit"] = data.FromUnit;
            ViewData["ToUnit"] = data.ToUnit;

            return View(nameof(Result));
        }
    }
}
