using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace VendingFranchiser.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Работает" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                    "Вышел из строя" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    "В ремонте/на обслуживании" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                    _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
                };
            }
            return new SolidColorBrush(Color.FromRgb(158, 158, 158));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}