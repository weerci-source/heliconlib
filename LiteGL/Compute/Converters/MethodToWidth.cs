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
            if (parameter == null) // Вычисляем ширину по всем столбцам
            {
                if (value is ListView lv)
                    if (lv.View is GridView gv)
                        return gv.Columns.Select(n => n.Width).Aggregate((n, next) => n + next);
            }
            else
            {
                IComputeMethod method = (IComputeMethod)value;
                ComputeFields field = (ComputeFields)parameter;
                if (method.Fields.Contains(field))
                {
                    Fields.Width.TryGetValue(field, out int width);
                    return width;
                }
            }
            return 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }
}
