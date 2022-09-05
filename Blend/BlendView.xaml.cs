using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiteGL.Core.Environment;

namespace Blend
{
    /// <summary>
    /// Логика взаимодействия для BlendView.xaml
    /// </summary>
    public partial class BlendView : BaseControl
    {

        public BlendView(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods)
        {
            InitializeComponent();
            DataContext = new BlendVM(profiles, computeMethods) { Caption = PluggersRes.main_menu_counting_mixture};
        }


        public override void InteractionExecute(InteractionMsg interactionMsg)
        {
            base.InteractionExecute(interactionMsg);
            switch (interactionMsg.Name)
            {
                case "ChangeMethod":
                    if (interactionMsg.obj1 is IComputeMethod cm)
                    {
                        int unk = cm.Profiles.Count(n => n.IsUnknown);
                        if (unk == 0)
                            return;

                        int cnt = cm.Profiles.Count - unk;
                        switch (cnt)
                        {
                            case 1:
                                cbxThird.SelectedIndex = -1;
                                cbxThird.SelectedIndex = -1;
                                break;
                            case 2:
                                cbxSecond.SelectedIndex = -1;
                                break;
                            default:
                                break;
                        }
                    }
                    break;
                default:
                    break;
            }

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
            if (sender is Button btn)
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Common.Routing.FindVisualChildren<RadioButton>(this).ElementAt(0).IsChecked = true;
            rbP.IsChecked = true;
            cbPopulations.SelectionChanged += Population_Changed;
        }

        private void Population_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is BlendVM rvm)
            {
                PEnviron.CurrentId = (rvm.ViewPopulation.CurrentItem as Population).Id;
                rvm.SelectPopulationCommand.Execute(null);
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is BlendVM dc)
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
        }

        private void Options_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is BlendVM dc)
            {
                dc.SelectOptionCommand.Execute(ComputeCommon.GetComputeOptionTypeByName(rb.Name));
            }
        }
    }
}
