using Microsoft.AspNetCore.Mvc.Rendering;

namespace Unit_Converter.Models
{
    public class TemperatureViewModel
    {
        public double Amount { get; set; } = 0;
        public string FromUnit { get; set; } = "";
        public string ToUnit { get; set; } = "";

        public List<SelectListItem> Units { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Text = "Celsius", Value = "C"},
            new SelectListItem { Text = "Fahrenheit", Value = "F"},
            new SelectListItem { Text = "Kelvin", Value = "K"}
        };
    }
}
