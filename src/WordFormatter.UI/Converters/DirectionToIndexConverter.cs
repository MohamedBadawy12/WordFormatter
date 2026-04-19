using System.Globalization;
using System.Windows.Data;
using WordFormatter.Core.Models;

namespace WordFormatter.UI.Converters
{
    public class DirectionToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TextDirection d)
                return (int)d;
            return 2;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int i)
                return (TextDirection)i;
            return TextDirection.Auto;
        }
    }
}
