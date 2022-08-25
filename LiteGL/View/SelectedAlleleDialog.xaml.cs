using LiteGL.CommonSet;
using LiteGL.Core.Extensions;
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
            lvAllelies.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription("Ord",
                System.ComponentModel.ListSortDirection.Ascending));
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            lvAllelies.UnselectAll();
            if (DataContext is SelectAlleleDialogVM sad && sender is CheckBox cbx)
            {
                if ((bool)cbx.IsChecked)
                    (cbx.Tag as Allele).SetValue(WpfExtensions.IsCheckedProperty, true);
                else
                    (cbx.Tag as Allele).SetValue(WpfExtensions.IsCheckedProperty, false);

                sad.CheckEnabled();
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

        private void btnAlleleTemp_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(tbxTempAllele.Text))
                return;

            if (DataContext is SelectAlleleDialogVM sad)
            {
                List<Allele> list = lvAllelies.Items.Cast<Allele>().ToList();
                string name = tbxTempAllele.Text.Replace(',', '.');
                int idx = list.FindIndex(n => n.Name == name);
                if (idx >= 0)
                {
                    tbxTempAllele.Text = String.Empty;
                }
                else
                {
                    tbxTempAllele.Text = String.Empty;
                    sad.Allelies.Add(new CheckedAllele { Id = 0, IsChecked = true, LocusId = sad.Locus.Id, Name = name, Freq = sad.Locus.MinFreq, Ord = Common.GetDouble(name) });
                    list = lvAllelies.Items.Cast<Allele>().ToList();
                    idx = list.FindIndex(n => n.Name == name);
                }
                list[idx].SetValue(WpfExtensions.IsCheckedProperty, true);
                lvAllelies.SelectedIndex = idx;
                lvAllelies.ScrollIntoView(lvAllelies.SelectedItem);
                sad.CheckEnabled();
            }
        }

    }
}
