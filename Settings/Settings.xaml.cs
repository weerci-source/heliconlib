using LIteGL.Core.Win;
using LiteGL.CommonSet;
using Settings.Converters;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Settings
{
    /// <summary>
    /// Логика взаимодействия для Settings.xaml
    /// </summary>
    public partial class Settings : BaseControl
    {
        public Settings()
        {
            InitializeComponent();
            DataContext = new SettingsVM { Caption = PluggersRes.main_menu_administrations_settings};
            Loaded += Settings_Loaded;
        }

        private void Settings_Loaded(object sender, RoutedEventArgs e)
        {
            btnShowClose.Click += BtnShowClose_Click;
            cbxLang.SelectionChanged += ComboBox_SelectionChanged;
        }

        private void BtnShowClose_Click(object sender, RoutedEventArgs e)
        {
            if (spTree.Tag.ToString() == "1")
            {
                Storyboard sb = Resources["CloseMenu"] as Storyboard;
                sb.Begin(spTree);
                spTree.Tag = "0";
            }
            else
            {
                Storyboard sb = Resources["OpenMenu"] as Storyboard;
                sb.Begin(spTree);
                spTree.Tag = "1";
            }

        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is SettingsVM sm)
            {
                sm.SetLang.Execute(e.AddedItems[0]);
            }
        }

        private void TabControl_TextInput(object sender, TextCompositionEventArgs e)
        {
            SC.Item.SendAndCheckAdmin(e.Text);
            Debug.WriteLine(e.Text);
        }

        private void tbModerator_KeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is SettingsVM sm)
            {
                if (e.Key == Key.Enter)
                {
                    sm.CheckModeratorCommand.Execute(tbModerator);
                }
            }
        }

        private void ViewResult_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is SettingsVM sm)
            {
                sm.SetViewResult.Execute(e.AddedItems[0]);
            }
        }

        private void ViewCalcAvg_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is SettingsVM sm)
            {
                sm.SetCalcAvg.Execute(e.AddedItems[0]);
            }
        }

        private void ViewPopulation_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is SettingsVM sm)
            {
                sm.SetPopulation.Execute(e.AddedItems[0]);
            }
        }

        private void tvTemplates_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (DataContext is SettingsVM svm && e.NewValue is TreeViewItem tvi)
            {
                switch (tvi.Name)
                {
                    case "tviDirect":
                    case "tviCA":
                    case "tviCAA":
                    case "tviCKA":
                    case "tviProgenitors":
                    case "tviSiblings":
                    case "tviBlend2":
                    case "tviBlend3":
                    case "tviCards":
                        Storyboard sb = Resources["CloseMenu"] as Storyboard;
                        sb.Begin(spTree);
                        spTree.Tag = "0";
                        svm.SelectedTemplate = tvi.Name;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
