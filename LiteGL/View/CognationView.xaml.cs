using LiteGL.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for CognationView.xaml
    /// </summary>
    public partial class CognationView : Window
    {
        public CognationView()
        {
            InitializeComponent();
        }

        class Cw
        {
            public int Locus { get; set; } = LOCUS;
            public int Child { get; set; } = PERSON;
            public int FirstParent { get; set; } = ZERO;
            public int SecondParent { get; set; } = ZERO;
            public int Freq { get; set; } = FREQ;
            public int Formula { get; set; } = FORMULA;
            public int Result { get; set; } = RESULT;

            public static void Set(CognationView сve, Cw columnWidth)
            {
                try
                {
                    сve.clmLocus.Width = columnWidth.Locus;
                    сve.clmChild.Width = columnWidth.Child;
                    сve.clmFirstParent.Width = columnWidth.FirstParent;
                    сve.clmSecondParent.Width = columnWidth.SecondParent;
                    сve.clmFreq.Width = columnWidth.Freq;
                    сve.clmFormula.Width = columnWidth.Formula;
                    сve.clmResult.Width = columnWidth.Result;
                }
                catch 
                {
                }
            }

            public const int LOCUS = 100;
            public const int ZERO = 0;
            public const int PERSON = 120;
            public const int FREQ = 150;
            public const int FORMULA = 210;
            public const int RESULT = 110;
        }

        private void SelectionChangedChild(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox cb && DataContext is CognationVM cvm)
            {
                Cw.Set(this, new Cw());
                cvm.SelectedChild.Execute(cb.SelectedItem);
            }
        }

        private void SelectionChangedFirstParent(object sender, SelectionChangedEventArgs e)
        {
            Cw.Set(this, new Cw { FirstParent = Cw.PERSON });
            if (sender is ComboBox cb && DataContext is CognationVM cvm)
                cvm.SelectedFirstParent.Execute(cb.SelectedItem);
        }

        private void SelectionChangedSecondParent(object sender, SelectionChangedEventArgs e)
        {
            Cw.Set(this, new Cw { FirstParent = Cw.PERSON, SecondParent = Cw.PERSON });
            if (sender is ComboBox cb && DataContext is CognationVM cvm)
                cvm.SelectedSecondParent.Execute(cb.SelectedItem);
        }

        private void cbInvert_Checked(object sender, RoutedEventArgs e)
        {
            Cw.Set(this, new Cw { FirstParent = Cw.PERSON, SecondParent = Cw.PERSON });
            if (sender is CheckBox cb && DataContext is CognationVM cvm)
                cvm.CheckKnown.Execute(cb.IsChecked);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                if (sender is Button btn && DataContext is CognationVM cvm)
                {
                    switch (btn.Name)
                    {
                        case "btnFirtParent":
                            cvm.ClearFirstParentCommand.Execute(null);
                            break;
                        case "btnSecondParent":
                            cvm.ClearSecondParentCommand.Execute(null);
                            break;
                        default:
                            break;
                    }
                }

            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is CognationVM cvm)
            {
                Mouse.OverrideCursor = Cursors.Wait;

                try
                {
                    cvm.OpenCompareProfileCommand.Execute(null);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }
        }
    }
}
