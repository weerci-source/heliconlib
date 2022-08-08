using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.Win;
using System.Windows;
using System.Windows.Controls;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for GeneTable.xaml
    /// </summary>
    public partial class GeneTableView : BaseWindow
    {
        public GeneTableView()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && DataContext is GeneTableVM gtm)
                gtm.CheckItemCommand.Execute(cb.Tag);

        }
    }
}
