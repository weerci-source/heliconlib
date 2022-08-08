using LiteGL.CommonSet;
using LiteGL.Handlers;
using LiteGL.ViewModels;
using LIteGL.Core.Win;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Логика взаимодействия для SettingsAddView.xaml
    /// </summary>
    public partial class SettingsAddView : BaseWindow
    {

        public SettingsAddView()
        {
            InitializeComponent();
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

        //private void BtnClose_Click(object sender, RoutedEventArgs e)
        //{
        //    if (DataContext is SettingsVM sm)
        //    {
        //        sm.CloseAdminCommand.Execute(null);
        //        tcSettings.SelectedIndex = 0;
        //    }
        //}
    }
}
