using System;
using System.Globalization;
using System.Windows.Data;

namespace Work_time_system.Utils
{
    /// <summary>
    /// Конвертер для отображения nullable DateTime в формате "HH:mm".
    /// Если значение равно null, возвращает прочерк.
    /// </summary>
    public class NullableDateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
                return dateTime.ToString("HH:mm");
            return "—";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}