using LiteGL.CommonSet;
using LiteGL.Model;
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
            string tagName = "Blend_two_alleged_persons";
            IEnumerable<RadioButton> elements = Common.Routing.FindVisualChildren<RadioButton>(this).Where(x => x.Tag != null);
            MessageBox.Show(elements.Select(n => n.Tag.ToString()).Aggregate((n, next) => n + "\r\n" + next));
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is BlendVM bvm && sender is ComboBox cb)
            {
                switch (cb.Name)
                {
                    case "cbxBlend":
                        bvm.SelectProfileCommand.Execute(
                            new Tuple<int, Profile, Profile>(
                                0, 
                                e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                                e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
                        break;                                                                                                   
                    case "cbxFirst":                                                                                             
                        bvm.SelectProfileCommand.Execute(
                            new Tuple<int, Profile, Profile>(
                                1, 
                                e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                                e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
                        break;                                                                                                   
                    case "cbxSecond":                                                                                            
                        bvm.SelectProfileCommand.Execute(
                            new Tuple<int, Profile, Profile>(
                                2, 
                                e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                                e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
                        break;                                                                                                   
                    case "cbxThird":                                                                                             
                        bvm.SelectProfileCommand.Execute(
                            new Tuple<int, Profile, Profile>(
                                3, 
                                e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                                e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
                        break;
                    default:
                        break;
                }
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && DataContext is BlendVM dt)
            {
                switch (btn.Name)
                {
                    case "btnBlendClear":
                        cbxBlend.SelectedIndex = -1;
                        break;
                    case "btnFirstClear":
                        cbxFirst.SelectedIndex = -1;
                        break;
                    case "btnSecondClear":
                        cbxSecond.SelectedIndex = -1;
                        break;
                    case "btnThirdClear":
                        cbxThird.SelectedIndex = -1;
                        break;
                    default:
                        break;
                }
            }
        }

    }
}
