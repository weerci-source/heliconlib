using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LiteGL.Compute
{
    /// <summary>
    /// Логика взаимодействия для BlendView.xaml
    /// </summary>
    public partial class BlendView : BaseWindow
    {
        public BlendView()
        {
            InitializeComponent();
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

                        int cnt = cm.Count - unk;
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
            if (sender is Button btn && DataContext is BlendVM dt)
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
            Common.Routing.FindVisualChildren<RadioButton>(this).FirstOrDefault(x => x.Tag != null && x.Tag.ToString() == "b_allaged_alleged").IsChecked = true;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && DataContext is BlendVM dc)
            {
                dc.SelectMethodCommand.Execute(rb.DataContext);
            }

        }
    }
}
