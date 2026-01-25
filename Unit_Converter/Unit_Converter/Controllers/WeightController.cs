using Microsoft.AspNetCore.Mvc;
using Unit_Converter.Helpers;
using Unit_Converter.Models;

namespace Unit_Converter.Controllers
{
    public class WeightController : Controller
    {
        public IActionResult Index()
        {
            return View(new WeightViewModel());
        }

        [HttpPost]
        public IActionResult Result(WeightViewModel data)
        {
            ViewData["FromAmount"] = data.Amount;
            ViewData["ToAmount"] = WeightConverter.Convert(data.Amount, data.FromUnit, data.ToUnit);
            ViewData["FromUnit"] = data.FromUnit;
            ViewData["ToUnit"] = data.ToUnit;
            return View(nameof(Result));
        }
    }
}
