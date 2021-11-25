using LiteGL.CommonSet;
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
                Common.Routing.FindVisualChildren<RadioButton>(gbOptions).Where(n=>n.Visibility == Visibility.Visible).ElementAt(0).IsChecked = true;
                SetFielsWidth(dc);
            }
        }

        private void Options_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                switch (rb.Name)
                {
                    case "rbP":
                        dc.SelectOptionCommand.Execute(ComputeOptionType.P);
                        break;
                    case "rbLR":
                        dc.SelectOptionCommand.Execute(ComputeOptionType.LR);
                        break;
                    default:
                        dc.SelectOptionCommand.Execute(ComputeOptionType.PP);
                        break;
                }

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
    }
}
