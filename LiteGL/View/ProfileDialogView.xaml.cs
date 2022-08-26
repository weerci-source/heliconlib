using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using co = LIteGL.Core.Ordinary;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for ProfileDialogView.xaml
    /// </summary>
    public partial class ProfileDialogView : BaseWindow
    {
        private readonly FixList _LocusesFixList;

        public ProfileDialogView()
        {
            InitializeComponent();
            _LocusesFixList = new FixList(lvAlleles, lvAlleles.SelectedItem, Dispatcher);
            Loaded += ProfileDialogView_Loaded;
        }

        private void ProfileDialogView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProfileDialogVM pvm)
            {
                lvAlleles.SelectionChanged += lvAlleles_SelectionChanged;
                lvLocuses.SelectionChanged += lvLocuses_SelectionChanged;
                if (pvm.CurrentLocus != null)
                    lvLocuses.SelectedItem = pvm.ListLocuses.FirstOrDefault(n => n.Id == pvm.CurrentLocus.Id);
                else
                    lvAlleles.UnselectAll();
            }
        }

        private void FilterLocusBehind(object sender, FilterEventArgs e)
        {
            if (!(e.Item is CheckedLocus item))
            {
                e.Accepted = false;
                return;
            }

            e.Accepted = item.IsChecked;
        }

        private void lvAlleles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvAlleles.Items.CurrentItem is Locus locus)
            {
                List<CheckedLocus> list = lvLocuses.Items.Cast<CheckedLocus>().ToList();
                int idx = list.FindIndex(n => n.Id == locus.Id);
                lvLocuses.SelectedIndex = idx;
                lvLocuses.ScrollIntoView(lvLocuses.SelectedItem);
            }
        }

        private void lvLocuses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvLocuses.Items.CurrentItem is CheckedLocus locus)
            {
                List<Locus> list = lvAlleles.Items.Cast<Locus>().ToList();
                int idx = list.FindIndex(n => n.Id == locus.Id);
                lvAlleles.SelectedIndex = idx;
                lvAlleles.ScrollIntoView(lvAlleles.SelectedItem);
            }
        }

        private void lvAlleles_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ProfileDialogVM pvm && lvAlleles.Items.CurrentItem is Locus locus)
                pvm.AddAlleleCommand.Execute(locus);
        }

        private void cbCheckedLocus_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && DataContext is ProfileDialogVM pvm && cb.Tag is CheckedLocus locus)
            {
                pvm.SelectLocusCommand.Execute(cb.Tag);

                if (locus.IsChecked)
                    lvLocuses.Items.MoveCurrentTo(locus);
            }
        }

        private void cbCheckedLocus_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && DataContext is ProfileDialogVM pvm && cb.Tag is CheckedLocus locus)
            {
                if (co.Routine.Confirm(String.Format(Common.Res.MessageDeleteLocus, locus.Name), Common.Settings.EnableConfirmLocusAllDelete) == co.ConfirmResult.No)
                {
                    try
                    {
                        cb.Checked -= cbCheckedLocus_Checked;
                        cb.IsChecked = true;
                    }
                    finally
                    {
                        cb.Checked += cbCheckedLocus_Checked;
                    }

                    return;
                }
                else
                    pvm.SelectLocusCommand.Execute(cb.Tag);
            }
        }

        private void ListViewItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (sender is ListViewItem lvi && lvi.Content is CheckedLocus cl && DataContext is ProfileDialogVM pvm)
                {
                    pvm.DoubleAddAlleleCommand.Execute(cl);
                }
            }
        }

        private void LvAlleles_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is ProfileDialogVM pdvm && e.Key == Key.Delete)
            {
                switch (ctrl.Name)
                {
                    case "lvAlleles":
                        _DeleteLocuses();
                        _LocusesFixList.ReBound(lvAlleles.SelectedItem);
                        break;
                    default:
                        break;
                }
            }
        }

        private void HandleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ProfileDialogVM pvm && lvAlleles.Items.CurrentItem is Locus locus)
                pvm.AddAlleleCommand.Execute(locus);
        }

        private void MenuDeleteLocusClick(object sender, RoutedEventArgs e)
        {
            _DeleteLocuses();
        }

        private void _DeleteLocuses()
        {
            if (lvLocuses.Items.CurrentItem is CheckedLocus ch)
            {
                ch.IsChecked = false;
                return;
            }    

            if (lvAlleles.Items.CurrentItem is Locus l && DataContext is ProfileDialogVM pvm)
            {
                if (co.Routine.Confirm(String.Format(Common.Res.MessageDeleteLocus, l.Name), Common.Settings.EnableConfirmLocusAllDelete) == co.ConfirmResult.No)
                    return;
                else
                    pvm.DeleteUnexistLocus.Execute(l);
            }
        }

        private void lvAlleles_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
