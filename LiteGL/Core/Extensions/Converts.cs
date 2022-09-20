using LiteGL.CommonSet;
using comp = LiteGL.Compute;
using LiteGL.Research;
using Microsoft.Office.Interop.Word;
using System;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Linq;

namespace LiteGL.Core.Extensions
{
    public static class Converters
    {
        public static ConvertMessageType ConvertMessageType { get; } = new ConvertMessageType();

        public static ConvertProfileTypeColor ConvertProfileTypeColor { get; } = new ConvertProfileTypeColor();

        public static ConvertDoubleToString ConvertDoubleToString { get; } = new ConvertDoubleToString();

        public static ConvertNotMutableString ConvertNotMutableString { get; } = new ConvertNotMutableString();

        public static ConvertTitleApp ConvertTitleApp { get; } = new ConvertTitleApp();

        public static ConvertProbabilityToString ConvertProbabilityToString { get; } = new ConvertProbabilityToString();
    }

    public class ConvertProbabilityToString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double v)
                return v > 99.9999 ? ">99.9999" : v.ToString();
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConvertTitleApp : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value == PluggersRes.main_menu_new_project ? "" : value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConvertDoubleToString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double v)
                return RtfExcelOut.DoubletoString(v);

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConvertMessageType : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            MessageBoxImage img = (MessageBoxImage)value;
            switch (img)
            {
                case MessageBoxImage.Question:
                    return "../img/messagebox_question.ico";
                case MessageBoxImage.Error:
                    return "../img/messagebox_error.ico";
                case MessageBoxImage.Warning:
                    return "../img/messagebox_warning.ico";
                case MessageBoxImage.Information:
                    return "../img/messagebox_inform.ico";
            }

            return "../img/messagebox_inform.ico";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class ConvertProfileTypeColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            /*
                ID_FROM_FILE = 0;
                ID_EXPERT = 1;
                ID_CONTROL = 2;
                ID_PROFILE = 3; // CREATED
            */
            if (value is int profileType)
                switch (profileType)
                {
                    case 0:
                        return LiteGL.CommonSet.Common.Settings.PFromFile;
                    case 1:
                        return LiteGL.CommonSet.Common.Settings.PExpert;
                    case 2:
                        return LiteGL.CommonSet.Common.Settings.PControl;
                    default:
                        return LiteGL.CommonSet.Common.Settings.PCreated;
                }
            return LiteGL.CommonSet.Common.Settings.PCreated;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConvertNotMutableString : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is string str ? new StringBuilder(str).ToString() : "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}