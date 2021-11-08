using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace LiteGL.Compute
{
    public static class ComputeReports
    {
        public static void Blend(ComputeTable computeTable)
        {
            //Mouse.OverrideCursor = Cursors.Wait;
            //try
            //{
            //    try
            //    {
            //        string text = Fb.Dictionary.LoadReportFromDb(Settings.ToWord(computeTable.ComputeMethod.CodeNC));
            //        double resultMath = computeTable.Direct;
            //        double result_1Math = computeTable.InvertDirect;
            //        double resultInvers = computeTable.Reverse;
            //        double reversLR = computeTable.LR;

            //        switch (computeTable.ComputeMethod.CodeNC)
            //        {
            //            case NC.blend_ss:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P2, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    );
            //                break;
            //            case NC.blend_ks:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
            //                    .Replace(ReportToWord.D_KNOWN, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    );
            //                break;
            //            case NC.blend_su:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
            //                    );
            //                break;
            //            case NC.blend_sss:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P2, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P3, computeTable.ComputeMethod.Profiles[3]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    );
            //                break;
            //            case NC.blend_kss:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P2, computeTable.ComputeMethod.Profiles[3]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_KNOWN, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    );
            //                break;
            //            case NC.blend_ksu:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
            //                    .Replace(ReportToWord.D_KNOWN, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
            //                    );
            //                break;
            //            case NC.blend_suu:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
            //                    );
            //                break;
            //            case NC.blend_ssu:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
            //                    .Replace(ReportToWord.D_P1, computeTable.ComputeMethod.Profiles[1]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_P2, computeTable.ComputeMethod.Profiles[2]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_SMES, computeTable.ComputeMethod.Profiles[0]?.Profile?.Name)
            //                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
            //                    );
            //                break;
            //            default:
            //                new ReportToWord().Upload(text
            //                    .Replace(ReportToWord.D_TAB, getTableBlend(computeTable))
            //                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
            //                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
            //                    );
            //                break;
            //        }
            //    }
            //    catch (Exception err)
            //    {
            //        throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
            //    }
            //}
            //finally
            //{
            //    Mouse.OverrideCursor = Cursors.Arrow;
            //}
        }

        private static string getTableBlend(ComputeTable computeTable)
        {
            //            if (computeTable.Items.Count > 0 && computeTable.ComputeMethod.IsVisible("LR") == Visibility.Visible)
            //            {
            //                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
            //\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
            //\cell\ {Common.Res.LocusWindow_Freq}
            //\cell\ {Common.Res.CompareWindow_DirectF}
            //\cell\ {Common.Res.CompareWindow_ReverseF}
            //\cell {Common.Res.CompareWindow_Result} P (R) 
            //\cell {Common.Res.CompareWindow_Result} P (R')
            //\cell\row
            //";
            //                StringBuilder sb = new StringBuilder(header);
            //                foreach (ComputeRows item in computeTable.Items.Where(n=>n.obj1?.ToString() != "Last"))
            //                {
            //                    sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
            //\pard\intbl\fs23\b\qc {item.Direct.Locus.Name}\b0\cell 
            //\pard\intbl\qc {item.Direct.FreqAllelies}\cell
            //\pard\intbl\sb100\sa100\qc {item.Direct.ResultFormula.Formula}\cell
            //\pard\intbl\sb100\sa100\qc {item.Reverse.ResultFormula.Formula}\cell
            //\pard\intbl\sb100\sa100\qc {item.Direct.ResultFormula.Result:E3}\cell
            //\pard\intbl\sb100\sa100\qc {item.Reverse.ResultFormula.Result:E3}
            //\cell\row
            //");
            //                }

            //                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
            //\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
            //\pard\intbl\qc {computeTable.Direct:E3}\cell
            //\qc {computeTable.Reverse:E3}\b0\cell\row
            //");
            //                return sb.ToString();
            //            }
            //            else
            //            {
            //                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
            //\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
            //\cell\ {Common.Res.LocusWindow_Freq}
            //\cell\ {Common.Res.CompareWindow_Formula}
            //\cell\ {Common.Res.CompareWindow_Result}
            //\cell\row
            //";
            //                StringBuilder sb = new StringBuilder(header);
            //                foreach (ComputeRows item in computeTable.Items.Where(n => n.obj1?.ToString() != "Last"))
            //                {
            //                    _ = sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
            //\pard\intbl\fs23\b\qc {item.Direct.Locus.Name}\b0\cell 
            //\pard\intbl\qc {item.Direct.FreqAllelies}\cell
            //\pard\intbl\sb100\sa100\qc {item.Direct.ResultFormula.Formula}\cell
            //\pard\intbl\qc\cf1 {item.Direct.ResultFormula.Result:E3}\cell\row
            //");
            //                }

            //                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
            //\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
            //\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
            //\qc {computeTable.Direct:E3}\b0\cell\row
            //");

            //                return sb.ToString();
            //            }
            return "";
        }
    }
}
