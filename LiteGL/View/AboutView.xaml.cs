using LiteGL.ViewModels;
using LIteGL.Core.Win;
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
using System.Windows.Shapes;

namespace LiteGL.View
{
    /// <summary>
    /// Логика взаимодействия для AboutView.xaml
    /// </summary>
    public partial class AboutView : BaseWindow
    {
        public AboutView()
        {
            InitializeComponent();
            this.DataContext = new AboutVM();
        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            Process.Start("https://e.mail.ru/compose/?mailto=mailto%3alitegenelib@yandex.ru");
        }
    }
}
