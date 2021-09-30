using LiteGL.CommonSet;
using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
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

        /// <summary>
        /// Converts string to Visiable, if string is empty or null, then return Collapsed, otherwise Visiable
        /// </summary>
        public static ConvertEmptyStringToVisible ConvertEmptyStringToVisible { get; } = new ConvertEmptyStringToVisible();

        /// <summary>
        /// Convert name of method and name of filed to with for grid control
        /// </summary>
        public static ConverCompMethodToWidth ConverCompMethodToWidth { get; } = new ConverCompMethodToWidth();

        /// <summary>
        /// Convert name of method and name of filed to caption for grid control
        /// </summary>
        public static ConverCompMethodToCaption ConverCompMethodToCaption { get; } = new ConverCompMethodToCaption();

        public static ConvertOutFormatToValue ConvertOutFormatToValue { get; } = new ConvertOutFormatToValue();

        public static ConvertMethodToTotalWidth ConvertMethodToTotalWidth { get; } = new ConvertMethodToTotalWidth();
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
    public class ConvertEmptyStringToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value == string.Empty ? Visibility.Collapsed : Visibility.Visible;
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
    public class ConverCompMethodToWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string method = (string)value;
            string field = (string)parameter;

            switch (method)
            {
                case "Blend_two_alleged_persons":
                case "b_method_known_alleged":
                    switch (field)
                    {
                        case "fldThird":
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            break;
                    }
                    break;
                case "b_method_alleged_unknown":
                    if (field == "fldThird")
                            return 0;
                    break;
                case "b_method_3_alleged":
                case "b_method_known_2_alleged":
                    switch (field)
                    {
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
            switch (field)
            {
                case "fldThird":
                case "fldSecond":
                case "fldFirst":
                    return 105;
                case "fldFreq":
                    return 155;
                case "fldFormula":
                case "fldReversFormula":
                    return 210;
                case "fldResult":
                    return 110;
                default:
                    return 150;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConverCompMethodToCaption : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string method = (string)value;
            string field = (string)parameter;

            switch (method)
            {
                case "Blend_two_alleged_persons":
                case "b_method_known_alleged":
                case "b_method_known_2_alleged":
                case "b_method_3_alleged":
                    switch (field)
                    {
                        case "fldResult":
                            return Common.Res.CompareWindow_Result;
                        case "fldFormula":
                            return Common.Res.CompareWindow_Formula;
                        default:
                            return string.Empty;
                    }
                case "b_method_alleged_unknown":
                case "b_method_alleged_2_unknown":
                case "b_method_known_alleged_unknown":
                case "b_method_2_alleged_unknown":
                    switch (field)
                    {
                        case "fldResult":
                            return Common.Res.CompareWindow_ResultD_1;
                        case "fldFormula":
                            return Common.Res.CompareWindow_DirectF;
                        case "fldRevers":
                            return Common.Res.CompareWindow_ResultR_1;
                        case "fldReversFormula":
                            return Common.Res.CompareWindow_ReverseF;
                        default:
                            return string.Empty;
                    }
                default:
                    return string.Empty;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ConvertOutFormatToValue : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string method = (string)value;
            string field = (string)parameter;

            switch (method)
            {
                case "Blend_two_alleged_persons":
                    switch (field)
                    {
                        case "fldResult":
                            return Common.Res.CompareWindow_Result;
                        case "fldFormula":
                            return Common.Res.CompareWindow_Formula;
                        default:
                            return string.Empty;
                    }
                default:
                    return string.Empty;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class ConvertMethodToTotalWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ListView lv = (ListView)value;
            GridView gv = lv.View as GridView;
            return gv.Columns.Select(n => n.Width).Aggregate((n, next) => n + next);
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

