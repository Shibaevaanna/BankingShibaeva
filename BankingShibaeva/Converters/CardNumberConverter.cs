using System.Globalization;

namespace BankingShibaeva.Converters
{
    public class CardNumberConverter : CardNumberConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string cardNumber && cardNumber.Length == 16)
            {
                return $"•••• •••• •••• {cardNumber.Substring(12, 4)}";
            }
            return value ?? string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
