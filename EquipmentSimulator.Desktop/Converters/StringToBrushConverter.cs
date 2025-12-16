using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace EquipmentSimulator.Desktop.Converters
{
    public class StringToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string colorString)
            {
                return colorString switch
                {
                    "Gray" => Brushes.Gray,
                    "Green" => Brushes.Green,
                    "Blue" => Brushes.Blue,
                    "Orange" => Brushes.Orange,
                    "Red" => Brushes.Red,
                    "DarkRed" => Brushes.DarkRed,
                    _ => Brushes.Black
                };
            }
            return Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
