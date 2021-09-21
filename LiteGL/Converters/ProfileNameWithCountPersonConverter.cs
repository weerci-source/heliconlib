using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace LiteGL.Converters
{

    public static class Converters
    {
        public static ProfileNameWithCountPersonConverter ProfileNameWithCountPersonConverter { get; } = new ProfileNameWithCountPersonConverter();

        /// <summary>
        /// Converts int to visible, if int is greater than zero, then visible, otherwise collapsed
        /// </summary>
        public static ConvertIntToVisible ConvertIntToVisible { get; } = new ConvertIntToVisible();

        /// <summary>
        /// Converts bool to visible, if bool, then visible, otherwise collapsed
        /// </summary>
        public static ConvertBoolToVisible ConvertBoolToVisible { get; } = new ConvertBoolToVisible();

        /// <summary>
        /// Converts string to bool, if string is empty or null, then return false, otherwise true
        /// </summary>
        public static ConvertEmptyStringToBool ConvertEmptyStringToBool { get; } = new ConvertEmptyStringToBool();

        /// <summary>
        /// Converts null to bool, if value is null, then return false, otherwise true
        /// </summary>
        public static ConvertNullToBool ConvertNullToBool { get; } = new ConvertNullToBool();
    }

    public class ConvertIntToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int key)
                return key > 0 ? Visibility.Visible : Visibility.Collapsed;
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertBoolToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertEmptyStringToBool : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value != string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertNullToBool : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}

public class ProfileNameWithCountPersonConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter != null && parameter.ToString() == "EN")
            return ((DateTime)value).ToString("MM-dd-yyyy");

        return ((DateTime)value).ToString("dd.MM.yyyy");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }
}

