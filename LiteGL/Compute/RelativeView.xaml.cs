using LiteGL.CommonSet;
using LiteGL.Core;
using LiteGL.Model;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LiteGL.Compute
{
    /// <summary>
    /// Логика взаимодействия для RelativeView.xaml
    /// </summary>
    public partial class RelativeView : BaseWindow
    {
        public RelativeView()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           Common.Routing.FindVisualChildren<RadioButton>(this).ElementAt(0).IsChecked = true;
           rbP.IsChecked = true;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Name)
                {
                    case "btnZeroClear":
                        cbxZero.SelectedIndex = -1;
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
                    case "btnFourthClear":
                        cbxFourth.SelectedIndex = -1;
                        break;
                    default:
                        break;
                }
            }

        }
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is RelativeVM bvm && sender is ComboBox cb)
            {
                switch (cb.Name)
                {
                    case "cbxZero":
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
                    case "cbxFourth":
                        bvm.SelectProfileCommand.Execute(
                            new Tuple<int, Profile, Profile>(
                                4,
                                e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                                e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
                        break;
                    default:
                        break;
                }
            }
        }

        private void Method_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                System.Collections.Generic.IEnumerable<RadioButton> buttons = Common.Routing.FindVisualChildren<RadioButton>(gbOptions);
                foreach (RadioButton item in buttons)
                    item.Checked -= Options_Checked;
                
                RadioButton btn = buttons.Where(n => n.IsEnabled).ElementAt(0);
                btn.IsChecked = true;                                
                ComputeCommon.SetOptions(dc.CurrentMethod, ComputeCommon.GetComputeOptionTypeByName(btn.Name));

                dc.SelectMethodCommand.Execute(rb.DataContext);
                
                foreach (RadioButton item in buttons)
                    item.Checked += Options_Checked;

                SetFielsWidth(dc);


            }
        }

        private void Options_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                dc.SelectOptionCommand.Execute(ComputeCommon.GetComputeOptionTypeByName(rb.Name));
                SetFielsWidth(dc);
            }
        }

        private void SetFielsWidth(RelativeVM dc)
        {
            gvcLocus.Width = dc.CurrentMethod.Fields[ComputeFields.Locus].Width;
            gvcZero.Width = dc.CurrentMethod.Fields[ComputeFields.Zero].Width;
            gvcFirst.Width = dc.CurrentMethod.Fields[ComputeFields.First].Width;
            gvcSecond.Width = dc.CurrentMethod.Fields[ComputeFields.Second].Width;
            gvcThird.Width = dc.CurrentMethod.Fields[ComputeFields.Third].Width;
            gvcFourth.Width = dc.CurrentMethod.Fields[ComputeFields.Fourth].Width;
            gvcFreq.Width = dc.CurrentMethod.Fields[ComputeFields.Freq].Width;
            gvcFormula.Width = dc.CurrentMethod.Fields[ComputeFields.Formula].Width;
            gvcReversFormula.Width = dc.CurrentMethod.Fields[ComputeFields.ReversFormula].Width;
            gvcResult.Width = dc.CurrentMethod.Fields[ComputeFields.Result].Width;
            gvcRevers.Width = dc.CurrentMethod.Fields[ComputeFields.Revers].Width;
        }

        private void cbVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is ComboBox cb && !Convert.ToBoolean(e.NewValue) && DataContext is RelativeVM rvm)
            {
                Debug.WriteLine(cb.Name);
                rvm.ProfileList.Remove(cb.SelectedItem as Profile, new SortProfileLinq());
            }
            
        }
    }
}
