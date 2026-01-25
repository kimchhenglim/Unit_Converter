using Microsoft.AspNetCore.Mvc.Rendering;

namespace Unit_Converter.Models
{
    public class WeightViewModel
    {
        public double Amount { get; set; } = 0;
        public string FromUnit { get; set; } = "";
        public string ToUnit { get; set; } = "";

        public List<SelectListItem> Units { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Text = "Milligram", Value = "mg"},
            new SelectListItem { Text = "Gram", Value = "g"},
            new SelectListItem { Text = "Kilogram", Value = "kg"},
            new SelectListItem { Text = "Ounce", Value = "oz"},
            new SelectListItem { Text = "Pound", Value = "lb"},
        };
    }
}
