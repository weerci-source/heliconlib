using HLibCore.Models;
using HLibCore.Ordinary;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace HLibCore.Extensions
{
    public static class Converters
    {
        public static ConvertMessageType ConvertMessageType { get; } = new ConvertMessageType();
    }
    public class ConvertMessageType : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            MessageBoxImage img = (MessageBoxImage)value;
            switch (img)
            {
                case MessageBoxImage.Question:
                    return "img/messagebox_question.ico";
                case MessageBoxImage.Error:
                    return "img/messagebox_error.ico";
                case MessageBoxImage.Warning:
                    return "img/messagebox_warning.ico";
                case MessageBoxImage.Information:
                    return "img/messagebox_inform.ico";
            }

            return "img/messagebox_inform.ico";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

}