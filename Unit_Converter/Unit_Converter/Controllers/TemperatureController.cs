using Microsoft.AspNetCore.Mvc;
using Unit_Converter.Helpers;
using Unit_Converter.Models;

namespace Unit_Converter.Controllers
{
    public class TemperatureController : Controller
    {
        public IActionResult Index()
        {
            return View(new TemperatureViewModel());
        }

        [HttpPost]
        public IActionResult Result(TemperatureViewModel data)
        {
            ViewData["FromAmount"] = data.Amount;
            ViewData["ToAmount"] = TemperatureConverter.Convert(data.Amount, data.FromUnit, data.ToUnit);
            ViewData["FromUnit"] = data.FromUnit;
            ViewData["ToUnit"] = data.ToUnit;
            return View(nameof(Result));
        }
    }
}
