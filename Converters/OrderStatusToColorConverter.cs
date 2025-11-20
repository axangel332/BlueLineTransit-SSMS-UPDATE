using System.Globalization;

namespace BlueLineTransit_FinalProject.Converters
{
    public class OrderStatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string status)
            {
                return Color.FromArgb("#6B7280");
            }

            return status switch
            {
                "Pending" => Color.FromArgb("#F59E0B"),
                "In Transit" => Color.FromArgb("#3B82F6"),
                "Delivered" => Color.FromArgb("#10B981"),
                "Cancelled" => Color.FromArgb("#EF4444"),
                _ => Color.FromArgb("#6B7280")
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

