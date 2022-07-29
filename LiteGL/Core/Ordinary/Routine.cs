using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LIteGL.Core.Ordinary
{
    public static class Routine
    {

        #region Common command

        private static AllwaysExecCommand<string> helpCommand;
        /// <summary>
        /// Displays help for the window whose name is passed as a command parameter
        /// </summary>        
        public static AllwaysExecCommand<string> HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand<string>(
        winName =>
        {
            System.Windows.Forms.Help.ShowHelp(null, Common.HelpFile, System.Windows.Forms.HelpNavigator.Topic, winName);
        }));

        private static AllwaysExecCommand<object> _UserMessagesShowCommand;
        /// <summary>
        /// Displays list of error and message of application
        /// </summary>
        public static AllwaysExecCommand<object> UserMessagesShowCommand =>  _UserMessagesShowCommand ?? ( 
            _UserMessagesShowCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                PlugWindow.Create(new MessageView()).ShowDialog();
            }));

        #endregion

        #region Common function
        /// <summary>
        /// Returns the string representation of a double, as a double with a decimal separator taken from the system
        /// </summary>
        /// <param name="str">Еhe string representation as double</param>
        /// <returns>Double with a decimal separator taken from the system</returns>
        public static double GetDouble(string str)
        {
            string separator = CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;
            if (Double.TryParse(str, out double d))
                return d;
            else
                Double.TryParse(str.Replace('.', ',').Replace(",", separator), out d);

            return d;
        }

        /// <summary>
        /// Gets the minimum value of the position in the list from the selected ListView elements
        /// </summary>
        /// <param name="listVew">ListView where selected eltments</param>
        /// <returns>Min position or last position</returns>
        public static int GetMinListViewPosition(ListView listVew)
        {
            int result = listVew.Items.Count;
            foreach (var item in listVew.SelectedItems)
            {
                int curIdx = listVew.Items.IndexOf(item);
                result = result > curIdx ? curIdx : result;
            }
            return result;
        }

        public static bool Confirm(string text, bool confirm)
        {
            if (!confirm || Application.Current == null)
                return true;

            return MessageBox.Show(text, Application.Current.MainWindow.Name, MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK;
        }

        /// <summary>
        /// Если в настройках управляющие символы, то они преобразуются в char
        /// </summary>
        /// <param name="str">Строка для конвертации</param>
        /// <returns>Полученный символ</returns>
        public static char ToChar(string str)
        {
            if (str[0] == '\\')
            {
                switch (str.Last())
                {
                    case 't': return '\t';
                    case 'r': return '\r';
                    case 'v': return '\v';
                    case 'n': return '\n';
                    case 'b': return '\b';
                }
            }
            return str[0];
        }

        public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
        {
            return dictionary.TryGetValue(key, out TValue value) ? value : defaultValue;
        }


        #endregion

    }
}
