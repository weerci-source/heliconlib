using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Controls;
using System.Windows;

namespace LiteGL.Compute.Converters
{
    public class MethodToWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Вычисляем ширину по всем столбцам
            if (parameter == null)
            {
                if (value is ListView lv)
                    if (lv.View is GridView gv)
                        return gv.Columns.Select(n=>n.Width).Aggregate((n, next) => n + next);
            }

            IComputeMethod method = (IComputeMethod)value;
            if (method.IsVisible((string)parameter) == Visibility.Visible && method.IsEnabled((string)parameter) == true)
            {
                Fields.Width.TryGetValue((string)parameter, out int width);
                return width;
            }

            return 0;

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private Dictionary<string, int> fieldWidth = new Dictionary<string, int>
        {
            { "fldLocuses", 100 },
            { "fldBlend", 110 },
            { "fldFirst", 105 },
            { "fldSecond", 105 },
            { "fldThird", 105 },
            { "fldFourth", 105 },
            { "fldFreq", 150 },
            { "fldFormula", 210 },
            { "fldReversFormula", 210 },
            { "fldResult", 110 },
            { "fldRevers", 210 },
        };
    }
}
