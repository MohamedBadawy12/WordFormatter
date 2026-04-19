using System.Globalization;
using System.Windows.Data;
using WordFormatter.Core.Models;

namespace WordFormatter.UI.Converters
{
    public class TableAlignmentToIndexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TableAlignment ta)
                return (int)ta;
            return 2;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int i)
                return (TableAlignment)i;
            return TableAlignment.Center;
        }
    }
}
