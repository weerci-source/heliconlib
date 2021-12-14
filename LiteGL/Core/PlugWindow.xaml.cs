using HLibCore.Extensions;
using HLibCore.MVVM;
using HLibCore.Ordinary;
using HLibCore.Win;
using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HLibCore
{
    /// <summary>
    /// Логика взаимодействия для PlugWindow.xaml
    /// </summary>
    public partial class PlugWindow : BaseWindow
    {
        public static PlugWindow Create(BaseControl uc)
        {
            ResourceDictionary Dictionary = new ResourceDictionary { Source = new Uri("pack://application:,,,/LiteGL;component/Core/Win/HelWindowStyle.xaml") };
            if (uc != null && uc.DataContext is BaseVM bvm)
            {
                PlugWindow pW = new PlugWindow
                {
                    DataContext = bvm,
                    Help = uc.Help,
                    Title = bvm.Caption ?? PluggersRes.win_name,
                    Width = (int)uc.GetValue(WpfExtensions.WithParentProperty),
                    Height = (int)uc.GetValue(WpfExtensions.HeightParentProperty),
                };
                pW.WindowContent.Children.Add(uc);
                pW.Owner = uc.FindParentOfType<Window>() ?? Application.Current?.MainWindow;
                switch (bvm.DialogType)
                {
                    case DialogType.Modal:
                        pW.Style = (Style)Dictionary["HelDialogWindowStyle"];
                        break;
                    case DialogType.Message:
                        pW.Style = (Style)Dictionary["HelMessageWindowStyle"];
                        break;
                    default:
                        pW.Style = (Style)Dictionary["HelWindowStyle"];
                        break;
                }
                return pW;
            }
            else
            {
                PlugWindow pW = new PlugWindow
                {
                    Help = uc.Help,
                    Title = PluggersRes.messages_caption,
                    Width = (int)uc.GetValue(WpfExtensions.WithParentProperty),
                    Height = (int)uc.GetValue(WpfExtensions.HeightParentProperty),
                };
                pW.WindowContent.Children.Add(uc);
                pW.Owner = uc.FindParentOfType<Window>() ?? Application.Current?.MainWindow;
                pW.Style = (Style)Dictionary["HelMessageWindowStyle"];
                return pW;
            }
        }

        public PlugWindow()
        {
            InitializeComponent();
        }

        private void btnWindowClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Name)
                {
                    case "btnClose":
                        Close();
                        break;
                    case "btnMax":
                        WindowState = WindowState.Maximized;
                        break;
                    case "btnMin":
                        WindowState = WindowState.Minimized;
                        break;
                    case "btnNormal":
                        WindowState = WindowState.Normal;
                        break;
                    default:
                        break;
                }
            }

        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowContent.Children.RemoveAt(0);
        }

        public Grid WindowContent => tabPlugs;
    }
}
