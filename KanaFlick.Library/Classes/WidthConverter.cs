using System.Globalization;

namespace KanaFlick.Library.Classes
{
    public class WidthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double width)
            {
                // Add an offset to the width
                int offset = 4;

                if (width < 25)
                {
                    return 25 + offset;
                }

                return width + offset;
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}