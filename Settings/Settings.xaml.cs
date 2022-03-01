using HLibCore.Win;
using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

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
            DataContext = new SettingsVM();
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

    }
}
