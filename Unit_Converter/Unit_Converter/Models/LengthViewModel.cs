using Microsoft.AspNetCore.Mvc.Rendering;

namespace Unit_Converter.Models
{
    public class LengthViewModel
    {
        public double Amount { get; set; } = 0;
        public string FromUnit { get; set; } = "";
        public string ToUnit { get; set; } = "";

        public List<SelectListItem> Units { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Text = "Millimeter", Value = "mm"},
            new SelectListItem { Text = "Centimeter", Value = "cm"},
            new SelectListItem { Text = "Meter", Value = "m"},
            new SelectListItem { Text = "Kilometer", Value = "km"},
            new SelectListItem { Text = "Inch", Value = "in"},
            new SelectListItem { Text = "Foot", Value = "ft"},
            new SelectListItem { Text = "Yard", Value = "yd"},
            new SelectListItem { Text = "Mile", Value = "mi"}
        };
    }
}
