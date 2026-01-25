namespace Unit_Converter.Helpers
{
    public class TemperatureConverter
    {
        public static Dictionary<string, Func<double, double>> temperatureUnits = new Dictionary<string, Func<double, double>>
        {
            { "C", c => c },
            { "F", f => (f - 32) * 5 / 9 },
            { "K", k => k - 273.15 }
        };

        public static double Convert(double amount, string fromUnit, string toUnit)
        {
            if(!temperatureUnits.ContainsKey(fromUnit) || !temperatureUnits.ContainsKey(toUnit))
            {
                throw new ArgumentException("Invalid temperature unit.");
            }
            double amountInCelsius = temperatureUnits[fromUnit](amount);
            double convertedAmount = 0;
            switch (toUnit)
            {
                case "C":
                    convertedAmount = amountInCelsius;
                    break;
                case "F":
                    convertedAmount = (amountInCelsius * 9 / 5) + 32;
                break;
                case "K":
                    convertedAmount = amountInCelsius + 273.15;
                break;
                default:
                    throw new ArgumentException("Invalid temperature unit.");
            }
            return convertedAmount;
        }
    }
}
