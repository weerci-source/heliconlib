using LIteGL.Core.MVVM;
using LIteGL.Core.Ordinary;
using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Controls;
using LiteGL.Core.Environment;

namespace LIteGL.Core.Win
{
    /// <summary>
    /// The base window for all application windows. 
    /// Contains code for processing tasks: 
    /// 1. Show a message to the user 
    /// 2. Automatic unsubscription from messages when window closed
    /// 3. Remove registration in observers of dialog windows from DialogBeheviors
    /// </summary>
    public class BaseWindow : Window
    {
        public static readonly DependencyProperty CaptionProperty;
        static BaseWindow()
        {
            CaptionProperty = DependencyProperty.Register(
                            "Caption",
                            typeof(string),
                            typeof(BaseWindow),
                            new FrameworkPropertyMetadata( string.Empty));
            // остальной код
        }

        protected BaseWindow()
        {
            Loaded += BaseWindow_Loaded;
        }

        private void BaseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is BaseVM bvm)
            {
                bvm.RefreshCommand();
            }
        }

        /// <summary>
        /// String for call help system
        /// </summary>
        public string Help { get; set; }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            if (!e.Cancel)
            { 
                Common.SysMessage.Dispose(this.DataContext as BaseVM);
                if (this.DataContext is IEnviron ie)
                    ie.SetEnviron();
            }

            DialogBehavior.RemoveDialog();
        }


        public string Caption
        {
            get
            {
                return (string)GetValue(CaptionProperty);
            }
            set
            {
                SetValue(CaptionProperty, value);
            }
        }

        #region Show message or error

        /// <summary>
        /// Name of current application
        /// </summary>
        //public string Caption { get; set; } = Path.GetFileNameWithoutExtension(Application.ResourceAssembly.Location);

        /// <summary>
        /// Name of current message or error dialog's window
        /// </summary>
        public string CaptionErrorDialog => $"{Caption} - {PluggersRes.win_error_wnd_caption}";

        /// <summary>
        /// Displays a message to the user
        /// </summary>
        /// <param name="msg">Message for displaying</param>
        /// <param name="imgMessage">Images identifying the type of message</param>
        public void ShowHlMessage(string msg, MessageBoxImage imgMessage)
        {
            MessageBox.Show(msg, CaptionErrorDialog, MessageBoxButton.OK, imgMessage);
        }

        #endregion

    }
}
