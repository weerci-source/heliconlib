using LiteGL.CommonSet;
using LiteGL.Research;
using LiteGL.ViewModels;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for BlendView.xaml
    /// </summary>
    public partial class BlendVE : Window
    {
        public BlendVE()
        {
            InitializeComponent();
        }

        class Cw
        {
            public int First { get; set; } = PERSON;
            public int Second { get; set; } = PERSON;
            public int Thrid { get; set; } = ZERO;
            public int FreqAllele { get; set; } = FREQ;
            public int DirectHypo { get; set; } = FORMULA;
            public int RverseHypo { get; set; } = ZERO;
            public int ResultD { get; set; } = RESULT;
            public int ResultR { get; set; } = 0;

            public static void Set(BlendVE bve, Cw columnWidth)
            {
                bve.gvcFirst.Width = columnWidth.First;
                bve.gvcSecond.Width = columnWidth.Second;
                bve.gvcThrid.Width = columnWidth.Thrid;
                bve.gvcFreqAllele.Width = columnWidth.FreqAllele;
                bve.gvcDirectHypo.Width = columnWidth.DirectHypo;
                bve.gvcRverseHypo.Width = columnWidth.RverseHypo;
                bve.gvcResultD.Width = columnWidth.ResultD;
                bve.gvcResultR.Width = columnWidth.ResultR;
            }

            public const int PERSON = 105;
            public const int ZERO = 0;
            public const int FREQ = 150;
            public const int FORMULA = 210;
            public const int RESULT = 110;
        }

        private void rbChecked(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                if (DataContext is BlendVME dc && sender is RadioButton rb)
                {
                    switch (rb.Name)
                    {
                        case "rbP1P2":
                            gvcFirst.Header = gvcSecond.Header = lbFirst.Text = lbSecond.Text = Common.Res.BlendWindow_Allaged;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_Formula;
                            gvcResultD.Header = Common.Res.CompareWindow_Result;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Hidden;
                            Cw.Set(this, new Cw());
                            break;
                        case "rbKnownP1":
                            gvcFirst.Header = lbFirst.Text = Common.Res.BlendWindow_Known;
                            gvcSecond.Header = lbSecond.Text = Common.Res.BlendWindow_Allaged;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_Formula;
                            gvcResultD.Header = Common.Res.CompareWindow_Result;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Hidden;
                            Cw.Set(this, new Cw());
                            break;
                        case "rbP1Unknown":
                            gvcFirst.Header = lbFirst.Text = Common.Res.BlendWindow_Allaged;
                            gvcSecond.Header = lbSecond.Text = Common.Res.BlendWindow_Unknown;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_DirectF;
                            gvcResultD.Header = Common.Res.CompareWindow_ResultD_1;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Hidden;
                            Cw.Set(this, new Cw { Second = Cw.ZERO, RverseHypo = Cw.FORMULA, ResultR = Cw.RESULT });
                            break;
                        case "rbP1P2P3":
                            gvcFirst.Header = gvcSecond.Header = gvcThrid.Header = lbFirst.Text = lbSecond.Text = lbThird.Text = Common.Res.BlendWindow_Allaged;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_Formula;
                            gvcResultD.Header = Common.Res.CompareWindow_Result;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Visible;
                            Cw.Set(this, new Cw { Thrid = Cw.PERSON });
                            break;
                        case "rbKnownP1P":
                            gvcFirst.Header = lbFirst.Text = Common.Res.BlendWindow_Known;
                            gvcSecond.Header = gvcThrid.Header = lbSecond.Text = lbThird.Text = Common.Res.BlendWindow_Allaged;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_Formula;
                            gvcResultD.Header = Common.Res.CompareWindow_Result;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Visible;
                            Cw.Set(this, new Cw { Thrid = Cw.PERSON });
                            break;
                        case "rpKnownP1Unknown":
                            gvcFirst.Header = lbFirst.Text = Common.Res.BlendWindow_Known;
                            gvcSecond.Header = lbSecond.Text = Common.Res.BlendWindow_Allaged;
                            gvcThrid.Header = lbThird.Text = Common.Res.BlendWindow_Unknown;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_DirectF;
                            gvcResultD.Header = Common.Res.CompareWindow_ResultD_1;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Visible;
                            Cw.Set(this, new Cw { RverseHypo = Cw.FORMULA, ResultR = Cw.RESULT });
                            break;
                        case "rpP1UnknownUnknown":
                            gvcFirst.Header = lbFirst.Text = Common.Res.BlendWindow_Allaged;
                            gvcSecond.Header = gvcThrid.Header = lbSecond.Text = lbThird.Text = Common.Res.BlendWindow_Unknown;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_DirectF;
                            gvcResultD.Header = Common.Res.CompareWindow_ResultD_1;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Visible;
                            Cw.Set(this, new Cw { Second = Cw.ZERO, RverseHypo = Cw.FORMULA, ResultR = Cw.RESULT });
                            break;
                        case "rpP1P1Unknown":
                            gvcFirst.Header = gvcSecond.Header = lbFirst.Text = lbSecond.Text = Common.Res.BlendWindow_Allaged;
                            gvcThrid.Header = lbThird.Text = Common.Res.BlendWindow_Unknown;
                            gvcDirectHypo.Header = Common.Res.CompareWindow_DirectF;
                            gvcResultD.Header = Common.Res.CompareWindow_ResultD_1;
                            lbThird.Visibility = cbThird.Visibility = Visibility.Visible;
                            Cw.Set(this, new Cw { RverseHypo = Cw.FORMULA, ResultR = Cw.RESULT });
                            break;
                        default:
                            break;
                    }
                    dc.SelectMethod.Execute(sender);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }


        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                if (DataContext is BlendVME dc)
                {
                    dc.SelectPerson.Execute(sender);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }
    }

}
