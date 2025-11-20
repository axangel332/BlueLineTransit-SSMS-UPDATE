using System.Globalization;

namespace BlueLineTransit_FinalProject
{
    public class StatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Active" => Color.FromArgb("#3B82F6"), // Blue
                    "On Leave" => Color.FromArgb("#F59E0B"), // Amber/Orange
                    "Maintenance" => Color.FromArgb("#9CA3AF"), // Light Gray
                    "Archived" => Color.FromArgb("#6B7280"), // Gray
                    _ => Color.FromArgb("#6B7280") // Default gray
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

