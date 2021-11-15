using LiteGL.CommonSet;
using LiteGL.Compute.Converters;
using LiteGL.Model;
using System;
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

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                dc.SelectMethodCommand.Execute(rb.DataContext);
            }
        }

        private void Options_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                switch (rb.Name)
                {
                    case "rbP":
                        dc.SelectLRCommand.Execute(ComputeOptionType.P);
                        break;
                    case "rbLR":
                        dc.SelectLRCommand.Execute(ComputeOptionType.LR);
                        break;
                    default:
                        dc.SelectLRCommand.Execute(ComputeOptionType.PP);
                        break;
                }

                gvcLocus.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Locus, CultureInfo.CurrentCulture);
            //    gvcZero.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Zero, CultureInfo.CurrentCulture);
            //    gvcFirst.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.First, CultureInfo.CurrentCulture);
            //    gvcSecond.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Second, CultureInfo.CurrentCulture);
            //    gvcThird.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Third, CultureInfo.CurrentCulture);
            //    gvcFourth.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Fourth, CultureInfo.CurrentCulture);
            //    gvcFreq.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Freq, CultureInfo.CurrentCulture);
            //    gvcFormula.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Formula, CultureInfo.CurrentCulture);
            //    gvcReversFormula.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.ReversFormula, CultureInfo.CurrentCulture);
            //    gvcResult.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Result, CultureInfo.CurrentCulture);
            //    gvcRevers.Width = (int)new MethodToWidth().Convert(dc.ComputeTable.ComputeMethod, null, ComputeFields.Revers, CultureInfo.CurrentCulture);
            }
        }
    }
}
