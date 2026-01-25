namespace Unit_Converter.Helpers
{
    public class WeightConverter
    {
        public static Dictionary<string, double> weightUnits = new Dictionary<string, double>
        {
            { "mg", 0.000001 },
            { "g", 0.001 },
            { "kg", 1.0 },
            { "oz", 0.0283495 },
            { "lb", 0.453592 }
        };
        public static double Convert(double amount, string fromUnit, string toUnit)
        {
            if(!weightUnits.ContainsKey(fromUnit) || !weightUnits.ContainsKey(toUnit))
            {
                throw new ArgumentException("Invalid weight unit.");
            }
            double amountInKg = amount * weightUnits[fromUnit];
            double convertedAmount = amountInKg / weightUnits[toUnit];
            return convertedAmount;
        }
    }
}
