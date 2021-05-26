using LiteGL.CommonSet;
using LiteGL.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{

    /// <summary>
    /// Interaction logic for LocusView.xaml
    /// </summary>
    public partial class LocusView : Window
    {
        private readonly FixList locusFl, alleleFl;

        public LocusView()
        {
            InitializeComponent();
            locusFl = new FixList(lvLocuses, lvLocuses.SelectedItem, Dispatcher);
            alleleFl = new FixList(lvAlleles, lvAlleles.SelectedItem, Dispatcher);
        }

        private void HandleLotusDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem lv && DataContext is LocusVM lvm)
                lvm.EditLocusCommand.Execute(lv);
        }
        private void HandleAlleleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListViewItem lv && DataContext is LocusVM lvm)
                lvm.EditAlleleCommand.Execute(lvAlleles.Items.CurrentItem);
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Control control && DataContext is LocusVM lvm)
            {
                string tag = control.Tag.ToString();
                switch (tag)
                {
                    case "addAllele":
                        lvm.AddAlleleCommand.Execute(lvAlleles.Items.CurrentItem);
                        break;
                    case "editAllele":
                        lvm.EditAlleleCommand.Execute(lvAlleles.Items.CurrentItem);
                        break;
                    case "deleteAllele":
                        lvm.DeleteAlleleCommand.Execute(lvAlleles.SelectedItems);
                        alleleFl.ReBound(lvAlleles.SelectedItem);
                        break;
                    case "synonym":
                        lvm.ShowSynWindowsCommand.Execute(lvAlleles.Items.CurrentItem);
                        break;
                    case "deleteLocus":
                        lvm.DeleteLocusCommand.Execute(lvLocuses.SelectedItems);
                        locusFl.ReBound(lvLocuses.SelectedItem);
                        break;
                    case "to_excel":
                        lvm.ToExcelCommand.Execute(null);
                        break;
                    default:
                        break;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && DataContext is LocusVM lvm)
            {
                switch (btn.Name)
                {
                    case "btnMoveUp":
                        lvm.UpLocusCommand.Execute(null);
                        break;
                    case "btnMoveDown":
                        lvm.DownLocusCommand.Execute(null);
                        break;
                    default:
                        break;
                }
                lvLocuses.ScrollIntoView(lvLocuses.SelectedItem);
            }
        }

        private void lvAlleles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDeleteAllele.IsEnabled = btnEditAllele.IsEnabled = lvAlleles.SelectedItem != null;
        }

        private void list_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is LocusVM lvm && e.Key == Key.Delete)
            {
                switch (ctrl.Name)
                {
                    case "lvAlleles":
                        lvm.DeleteAlleleCommand.Execute(lvAlleles.SelectedItems);
                        alleleFl.ReBound(lvAlleles.SelectedItem);
                        break;
                    case "lvLocuses":
                        lvm.DeleteLocusCommand.Execute(lvLocuses.SelectedItems);
                        locusFl.ReBound(lvLocuses.SelectedItem);
                        break;
                    default:
                        break;
                }
            }
        }

    }
}
