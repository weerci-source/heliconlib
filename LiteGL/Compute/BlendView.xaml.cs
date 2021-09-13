using System;
using System.Collections.Generic;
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

namespace LiteGL.Compute
{
    /// <summary>
    /// Логика взаимодействия для BlendView.xaml
    /// </summary>
    public partial class BlendView : Window
    {
        public BlendView()
        {
            InitializeComponent();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.RemovedItems.Count == 0)
                return;

            if (sender is ComboBox cmb && DataContext is BlendVM bvm)
            {
                //bvm.SelectProfileCommand.Execute(e.AddedItems[0]);
            }
        }
    }
}
