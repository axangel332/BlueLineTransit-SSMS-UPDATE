using System.Globalization;

namespace BlueLineTransit_FinalProject
{
    public class RoleToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string role)
            {
                return role switch
                {
                    "Admin" => Color.FromArgb("#3B82F6"), // Blue
                    "Dispatcher" => Color.FromArgb("#10B981"), // Green
                    "Staff" => Color.FromArgb("#6366F1"), // Indigo
                    _ => Color.FromArgb("#6B7280") // Gray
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

