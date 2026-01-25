namespace Unit_Converter.Helpers
{
    public class LengthConverter
    {
        public static Dictionary<string, double> lengthUnits = new Dictionary<string, double>
        {
            { "mm", 0.001 },
            { "cm", 0.01 },
            { "m", 1.0 },
            { "km", 1000.0 },
            { "in", 0.0254 },
            { "ft", 0.3048 },
            { "yd", 0.9144 },
            { "mi", 1609.34 }
        };

        public static double Convert(double amount, string fromUnit, string toUnit)
        {
            if(!lengthUnits.ContainsKey(fromUnit) || !lengthUnits.ContainsKey(toUnit))
            {
                throw new ArgumentException("Invalid length unit.");
            }
            double amountInMeters = amount * lengthUnits[fromUnit];
            double convertedAmount = amountInMeters / lengthUnits[toUnit];
            return convertedAmount;
        }
    }
}
