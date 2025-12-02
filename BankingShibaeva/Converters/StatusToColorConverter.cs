using System.Globalization;

namespace BankingShibaeva.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.ToLower() switch
                {
                    "active" or "активный" or "active" or "выполнено" or "completed" => Color.FromArgb("#27AE60"),
                    "pending" or "в обработке" or "на рассмотрении" => Color.FromArgb("#F39C12"),
                    "blocked" or "заблокирован" or "отклонено" => Color.FromArgb("#E74C3C"),
                    _ => Color.FromArgb("#7F8C8D")
                };
            }
            return Color.FromArgb("#7F8C8D");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
