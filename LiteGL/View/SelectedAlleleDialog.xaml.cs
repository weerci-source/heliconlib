using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for SelectedAlleleDialog.xaml
    /// </summary>
    public partial class SelectedAlleleDialog : BaseWindow
    {

        public SelectedAlleleDialog()
        {
            InitializeComponent();
        }

        private void cbAllele_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is SelectAlleleDialogVM svm && lvAllelies.SelectedItem is CheckedAllele ca)
            {
                if (ca.Id < 0)
                    return;

                svm.IsChecked = true;
                svm.IsEnabled = true;
            }
        }

        private void cbAllele_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && DataContext is SelectAlleleDialogVM svm && lvAllelies.SelectedItem is CheckedAllele ca)
            {
                if (ca.Id <= 0)
                    return;

                if (svm.IsHandleVisible == Visibility.Visible)
                {
                    svm.IsChecked = false;
                    svm.IsEnabled = true;
                    return;
                }

                if (Common.Routing.MessageConfirm(Common.Settings.EnableConfirmAlleleAllDelete, Common.Res.LocusWindow_AlleleDelete,
                        String.Format(Common.Res.MessageDeleteAllele, cb.Content), (BaseVM)DataContext))
                { 
                    svm.IsChecked = false;
                    svm.IsEnabled = true;
                }
                else
                    try
                    {
                        cb.Checked -= cbAllele_Checked;
                        cb.IsChecked = true;
                    }
                    finally
                    {
                        cb.Checked += cbAllele_Checked;
                    }
            }
        }

        private void btnTmpAllele_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && DataContext is SelectAlleleDialogVM sad)
            {
                int idx = lvAllelies.SelectedIndex;

                switch (btn.Name)
                {
                    case "btnAddTmpAllele":
                        sad.AddTempAllele.Execute(null);
                        lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                        break;
                    case "btnEditTmpAllele":
                        sad.EditTempAllele.Execute(lvAllelies.Items.CurrentItem);
                        lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                        break;
                    case "btnDeleteTmpAllele":
                        sad.DeleteTempAllele.Execute(lvAllelies.SelectedItems);
                        lvAllelies.SelectedIndex = idx == 1 ? 1 : idx - 1;
                        lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                        break;
                    case "btnDeleteAllTmpAllele":
                        sad.DeleteAllTempAllele.Execute(lvAllelies.SelectedItems);
                        break;
                    default:
                        break;
                }
            }
        }
        private void btnAlleleTemp_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(tbxTempAllele.Text))
                return;

            if (DataContext is SelectAlleleDialogVM sad)
            {
                List<CheckedAllele> list = lvAllelies.Items.Cast<CheckedAllele>().ToList();
                string name = tbxTempAllele.Text.Replace(',','.');
                int idx = list.FindIndex(n => n.Name == name);
                if (idx >= 0)
                {
                    tbxTempAllele.Text = String.Empty;
                }
                else
                {
                    tbxTempAllele.Text = String.Empty;
                    sad.Allelies.Add(new CheckedAllele { Id = 0, IsChecked = true, LocusId = sad.Locus.Id, Name = name, Freq = sad.Locus.MinFreq, Ord = Common.GetDouble(name)} );
                    list = lvAllelies.Items.Cast<CheckedAllele>().ToList();
                    idx = list.FindIndex(n => n.Name == name);
                }
                lvAllelies.SelectedIndex = idx;
                list[idx].IsChecked = true;
                lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                sad.IsEnabled = true;
            }
        }

        private void tbxTempAllele_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (String.IsNullOrEmpty(tbxTempAllele.Text))
                    return;
                btnAlleleTemp_Click(null, null);
                tbxTempAllele.Text = String.Empty;
                tbxTempAllele.Focus();
                e.Handled = true;
            }
        }
    }
}
