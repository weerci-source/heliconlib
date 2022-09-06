using LiteGL.Core.Environment;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HelLocus.Converters
{
    public class MutationClearVisiable : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int locusId && locusId != 0)
                return Mutations.Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item4 ? Visibility.Collapsed : Visibility.Visible;
            
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
