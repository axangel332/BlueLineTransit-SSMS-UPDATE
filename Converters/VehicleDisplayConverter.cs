using System.Globalization;

namespace BlueLineTransit_FinalProject.Converters
{
    public class VehicleDisplayConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Models.Vehicle vehicle)
            {
                return $"{vehicle.VehicleId} ({vehicle.Model})";
            }
            return string.Empty;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

