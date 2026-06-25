using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ITProjectCostCalculator.Helpers
{
    public class ResourceTypeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var type = value as string ?? string.Empty;
            var param = parameter as string ?? string.Empty;
            return string.Equals(type, param, StringComparison.OrdinalIgnoreCase) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
