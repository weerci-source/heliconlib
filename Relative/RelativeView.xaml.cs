using LIteGL.Core.Win;
using LiteGL;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using LiteGL.Core.Environment;

namespace Relative
{
    /// <summary>
    /// Логика взаимодействия для RelativeView.xaml
    /// </summary>
    public partial class RelativeView : BaseControl
    {
        public RelativeView(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods)
        {
            InitializeComponent();
            DataContext = new RelativeVM(profiles, computeMethods) { Caption = PluggersRes.main_menu_counting_kinship};
            greateMethods("Progenitors", spProgenitors);
            greateMethods("Parents", spParents);
            greateMethods("Siblings", spSiblings);
        }

        private void greateMethods(string groupName, StackPanel sp)
        {
            if (DataContext is RelativeVM rvm)
            {
                IEnumerable<IComputeMethod> methods;
                switch (groupName)
                {
                    case "Progenitors":
                        methods = rvm.Progenitors;
                        break;
                    case "Parents":
                        methods = rvm.Parents;
                        break;
                    case "Siblings":
                        methods = rvm.Siblings;
                        break;
                    default:
                        methods = null;
                        break;
                }
                for (int i = 0; i < methods.Count(); i++)
                {
                    RadioButton rb = new RadioButton
                    {
                        Name = methods.ElementAt(i).Type,
                        GroupName = "Methods",
                        Content = methods.ElementAt(i).Caption,
                        ToolTip = methods.ElementAt(i).Caption,
                        DataContext = methods.ElementAt(i)
                    };
                    RegisterName(rb.Name, rb);
                    rb.Checked += Method_Checked;
                    sp.Children.Add(rb);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            rbP.IsChecked = true;
            TabItem ti = tcTypeMethods.Items[0] as TabItem;
            var rb = Common.Routing.FindVisualChildren<RadioButton>(tcTypeMethods).FirstOrDefault();
            tcTypeMethods.SelectionChanged += tcTypeMethods_SelectionChanged;
            if (rb != null)
                rb.IsChecked = true;
            cbPopulations.SelectionChanged += Population_Changed;

        }

        private void tcTypeMethods_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl tc)
            {
                switch (tc.SelectedIndex)
                {
                    case 1:
                        _SelectMethod(spProgenitors, RC.TypeOfCompute.r_child_grand_verifed);
                        break;
                    case 2:
                        _SelectMethod(spSiblings, RC.TypeOfCompute.r_checked_person_allaged_sibling);
                        break;
                    default:
                        _SelectMethod(spParents, RC.TypeOfCompute.r_child_alleged);
                        break;
                }
            }
        }

        private void _SelectMethod(StackPanel sp, string buttonName)
        {
            IEnumerable<RadioButton> buttons = Common.Routing.FindVisualChildren<RadioButton>(sp);
            RadioButton button = buttons.Where(r => r.IsChecked == true).FirstOrDefault();
            if (button == null)
            {
                button = FindName(buttonName) as RadioButton;
                button.IsChecked = true;
            }
            Method_Checked(button, null);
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
                int i = getIndexByName(cb.Name);
                bvm.SelectProfileCommand.Execute(
                    new Tuple<int, Profile, Profile>(
                         i,
                         e.RemovedItems.Count == 0 ? null : e.RemovedItems[0] as Profile,
                         e.AddedItems.Count == 0 ? null : e.AddedItems[0] as Profile));
            }
        }

        private int getIndexByName(string name)
        {
            switch (name)
            {
                case "cbxZero":
                    return 0;
                case "cbxFirst":
                    return 1;
                case "cbxSecond":
                    return 2;
                case "cbxThird":
                    return 3;
                case "cbxFourth":
                    return 4;
                default:
                    return -1;
            }
        }

        private void Method_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is RelativeVM dc)
            {
                IEnumerable<RadioButton> buttons = Common.Routing.FindVisualChildren<RadioButton>(gbOptions);
                foreach (RadioButton item in buttons)
                    item.Checked -= Options_Checked;
                try
                {
                    IComputeMethod method = rb.DataContext as IComputeMethod;

                    ComputeOptionType cot = method.Options.Items.Where(n => n.IsEnable).ElementAt(0).Type;
                    switch (cot)
                    {
                        case ComputeOptionType.LR:
                            rbLR.IsChecked = true;
                            break;
                        case ComputeOptionType.PP:
                            rbPP.IsChecked = true;
                            break;
                        default:
                            rbP.IsChecked = true;
                            break;
                    }

                    ComputeCommon.SetOptions(method, cot);

                    dc.SelectMethodCommand.Execute(rb.DataContext);
                }
                finally
                {
                    foreach (RadioButton item in buttons)
                        item.Checked += Options_Checked;
                }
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

        private void Population_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is RelativeVM rvm)
            {
                PEnviron.CurrentId = (rvm.ViewPopulation.CurrentItem as Population).Id;
                rvm.SelectPopulationCommand.Execute(null);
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
                cb.SelectionChanged -= ComboBox_SelectionChanged;
                rvm.ProfileList.Select(getIndexByName(cb.Name), cb.SelectedItem as Profile, null, new SortProfileLinq());
                cb.SelectedIndex = -1;
                cb.SelectionChanged += ComboBox_SelectionChanged;
            }
        }

        private void Split_V_MousEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (App.Current.MainWindow.Cursor != Cursors.Wait)
                Mouse.OverrideCursor = Cursors.SizeWE;
        }

        private void Split_V__MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (App.Current.MainWindow.Cursor != Cursors.Wait)
                Mouse.OverrideCursor = Cursors.Arrow;

        }

    }
}
