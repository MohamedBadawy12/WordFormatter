using System.Globalization;
using System.Windows.Data;
using WordFormatter.Core.Models;

namespace WordFormatter.UI.Converters
{
    public class AlignmentToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TextAlignment ta)
                return (int)ta;
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int i)
                return (TextAlignment)i;
            return TextAlignment.Justify;
        }
    }
}
