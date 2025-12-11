using System.Globalization;

namespace BlueLineTransit_FinalProject
{
    public class StatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.ToLower() switch
                {
                    "available" => Color.FromArgb("#10B981"), // Green
                    "on leave" => Color.FromArgb("#F59E0B"),  // Orange
                    "archived" => Color.FromArgb("#6B7280"),  // Gray
                    _ => Color.FromArgb("#6B7280")            // Default gray
                };
            }
            return Color.FromArgb("#6B7280");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}