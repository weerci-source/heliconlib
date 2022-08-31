using LiteGL.Core.Extensions;
using LiteGL.Model;
using LIteGL.Core.MVVM;
using LIteGL.Core.Ordinary;
using LIteGL.Core.Win;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HelLocus
{
    /// <summary>
    /// Логика взаимодействия для HelLocuses.xaml
    /// </summary>
    public partial class HelLocuses : BaseControl
    {
        private readonly FixList locusFl, alleleFl;

        public HelLocuses()
        {
            InitializeComponent();
            DataContext = new HelLocusVM();
            locusFl = new FixList(lvLocuses, lvLocuses.SelectedItem, Dispatcher);
            alleleFl = new FixList(lvAllelies, lvAllelies.SelectedItem, Dispatcher);
        }

        private int _MinPos;
        public override void InteractionExecute(InteractionMsg interactionMsg)
        {
            switch (interactionMsg.Name)
            {
                case "MoveUpLocusCommand":
                case "MoveDownLocusCommand":
                case "AddLocusCommand":
                case "EditLocusCommand":
                    lvLocuses.ScrollIntoView(lvLocuses.SelectedItem);
                    break;
                case "DeleteLocusCommand":
                    if (_MinPos > 0)
                        lvLocuses.Items.MoveCurrentToPosition(_MinPos - 1);
                    else
                        lvLocuses.Items.MoveCurrentToFirst();

                    locusFl.ReBound(lvLocuses.SelectedItem);
                    lvLocuses.ScrollIntoView(lvLocuses.SelectedItem);
                    break;
                case "AddAlleleCommand":
                case "EditAlleleCommand":
                    lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                    break;
                case "DeleteAlleleCommand":
                    if (_MinPos > 0)
                        lvAllelies.Items.MoveCurrentToPosition(_MinPos - 1);
                    else
                        lvAllelies.Items.MoveCurrentToFirst();

                    alleleFl.ReBound(lvAllelies.SelectedItem);
                    lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                    break;
                default:
                    break;
            }

        }

        private void Locus_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is HelLocusVM hlvm)
            {
                hlvm.EditLocusCommand.Execute(lvLocuses.SelectedItem);
                lvLocuses.ScrollIntoView(lvLocuses.SelectedItem);
            }
        }

        private void Allele_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is HelLocusVM hlvm)
            {
                hlvm.EditAlleleCommand.Execute(lvAllelies.SelectedItem);
                lvLocuses.ScrollIntoView(lvAllelies.SelectedItem);
            }
        }

        private void lvPops_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is HelLocusVM hlvm)
            {
                hlvm.EditPopulationCommand.Execute(lvPops.SelectedItem);
                lvPops.ScrollIntoView(lvPops.SelectedItem);
            }
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            string name = (sender as FrameworkElement).Name;
            switch (name)
            {
                case "btnDelete":
                case "miDel":
                    _MinPos = Routine.GetMinListViewPosition(lvLocuses);
                    break;
                case "btnDeleteAllele":
                case "miDelAllele":
                    _MinPos = Routine.GetMinListViewPosition(lvAllelies);
                    break;
                case "miDelPop":
                case "btnPopDelete":
                    _MinPos = Routine.GetMinListViewPosition(lvPops);
                    break;
                default:
                    break;
            }
        }

        private void lvLocuses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is HelLocusVM hlvm)
                hlvm.RefreshCommand();
        }

        private void lvAllelies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is HelLocusVM hlvm)
                hlvm.RefreshCommand();
        }

        private void lvLocuses_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is HelLocusVM lvm && e.Key == Key.Delete)
            {
                switch (ctrl.Name)
                {
                    case "lvLocuses":
                        _MinPos = Routine.GetMinListViewPosition(lvLocuses);
                        lvm.DeleteLocusCommand.Execute(lvLocuses.SelectedItems);
                        break;
                    case "lvAllelies":
                        _MinPos = Routine.GetMinListViewPosition(lvAllelies);
                        lvm.DeleteAlleleCommand.Execute(lvAllelies.SelectedItems);
                        break;
                    case "lvPops":
                        _MinPos = Routine.GetMinListViewPosition(lvPops);
                        lvm.DeletePopulationCommand.Execute(lvPops.SelectedItems);
                        break;
                    default:
                        break;
                }

            }
            else if (DataContext is HelLocusVM lvm1)
            {
                switch (e.Key)
                {
                    case Key.Escape:
                        ((Population)lvPops.SelectedItem).SetValue(WpfExtensions.IsEditItemProperty, false);
                        tbx.Text = (lvPops.Items.CurrentItem as Population).Name;
                        break;
                    case Key.Enter:
                        Population p = new Population { Name = tbx.Text };
                        lvm1.EditPopulationCommand.Execute(p);
                        ((Population)lvPops.SelectedItem).SetValue(WpfExtensions.IsEditItemProperty, false);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
