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
        public static void Blend(ComputeTable computeTable, IComputeMethod cm)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                try
                {
                    string text = Fb.Dictionary.LoadReportTemplate(cm.Type);
                    double resultMath = computeTable.Direct;
                    double result_1Math = computeTable.InvertDirect;
                    double resultInvers = computeTable.Reverse;
                    double reversLR = computeTable.LR;

                    switch (cm.Type)
                    {
                        case "b_allaged_alleged":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_P2, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                );
                            break;
                        case "b_known_alleged":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_KNOWN, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_P1, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                );
                            break;
                        case "b_alleged_unknown":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case "b_alleged_alleged_alleged":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_P2, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_P3, cm.Profiles[3]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                );
                            break;
                        case "b_known_alleged_alleged":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_P1, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_P2, cm.Profiles[3]?.Profile?.Name)
                                .Replace(ReportToWord.D_KNOWN, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                );
                            break;
                        case "b_known_alleged_unknown":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(ReportToWord.D_KNOWN, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_P1, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case "b_alleged_unknown_unknown":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case "b_alleged_alleged_unknown":
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile?.Name)
                                .Replace(ReportToWord.D_P2, cm.Profiles[2]?.Profile?.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile?.Name)
                                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        default:
                            new ReportToWord().Upload(text
                                .Replace(ReportToWord.D_TAB, getTableBlend(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                );
                            break;
                    }
                }
                catch (Exception err)
                {
                    throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        public static void Relative(ComputeTable computeTable, IComputeMethod cm)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                try
                {
                    string text = Fb.Dictionary.LoadReportTemplate(cm.Type);

                    double resultMath = computeTable.Direct;
                    double result_1Math = computeTable.InvertDirect;
                    switch (cm.Type)
                    {
                        case "r_direct":
                            new ReportToWord().Upload(text?
                                .Replace(ReportToWord.D_TAB, getTableCognation(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1/resultMath))
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile.Name));
                            break;
                        case "r_child_alleged":
                            new ReportToWord().Upload(text?
                                .Replace(ReportToWord.D_TAB, getTableCognation(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile.Name));
                            break;
                        case "r_child_alleged_alleged":
                            new ReportToWord().Upload(text?
                                .Replace(ReportToWord.D_TAB, getTableCognation(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_P1, cm.Profiles[1]?.Profile.Name)
                                .Replace(ReportToWord.D_P2, cm.Profiles[2]?.Profile.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile.Name));
                            break;
                        case "r_child_known_alleged":
                            new ReportToWord().Upload(text?
                                .Replace(ReportToWord.D_TAB, getTableCognation(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_KNOWN, cm.Profiles[1]?.Profile.Name)
                                .Replace(ReportToWord.D_P1, cm.Profiles[2]?.Profile.Name)
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile.Name));
                            break;
                        default:
                            new ReportToWord().Upload(text?
                                .Replace(ReportToWord.D_TAB, getTableCognation(computeTable, cm))
                                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(ReportToWord.D_SMES, cm.Profiles[0]?.Profile.Name));
                            break;
                    }
                }
                catch (Exception err)
                {
                    throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        private static string getTableBlend(ComputeTable computeTable, IComputeMethod cm)
        {
            if (computeTable.Items.Count > 0 && cm.Options.HasOption(ComputeOptionType.LR))
            {
                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
\cell\ {Common.Res.LocusWindow_Freq}
\cell\ {Common.Res.CompareWindow_DirectF}
\cell\ {Common.Res.CompareWindow_ReverseF}
\cell {Common.Res.CompareWindow_Result} P (R) 
\cell {Common.Res.CompareWindow_Result} P (R')
\cell\row
";
                StringBuilder sb = new StringBuilder(header);
                foreach (ComputeRow item in computeTable.Items.Where(n => n.obj1?.ToString() != "Last"))
                {
                    sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\fs23\b\qc {item.Locus.Name}\b0\cell 
\pard\intbl\qc {item.Freq}\cell
\pard\intbl\sb100\sa100\qc {item.DirectFormula}\cell
\pard\intbl\sb100\sa100\qc {item.ReversFormula}\cell
\pard\intbl\sb100\sa100\qc {item.DirectResult:E3}\cell
\pard\intbl\sb100\sa100\qc {item.ReversResult:E3}
\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\pard\intbl\qc {computeTable.Direct:E3}\cell
\qc {computeTable.Reverse:E3}\b0\cell\row
");
                return sb.ToString();
            }
            else
            {
                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
\cell\ {Common.Res.LocusWindow_Freq}
\cell\ {Common.Res.CompareWindow_Formula}
\cell\ {Common.Res.CompareWindow_Result}
\cell\row
";
                StringBuilder sb = new StringBuilder(header);
                foreach (ComputeRow item in computeTable.Items.Where(n => n.obj1?.ToString() != "Last"))
                {
                    _ = sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\fs23\b\qc {item.Locus.Name}\b0\cell 
\pard\intbl\qc {item.Freq}\cell
\pard\intbl\sb100\sa100\qc {item.DirectFormula}\cell
\pard\intbl\qc\cf1 {item.DirectResult:E3}\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\qc {computeTable.Direct:E3}\b0\cell\row
");

                return sb.ToString();
            }
        }

        private static string getTableCognation(ComputeTable computeTable, IComputeMethod cm)
        {
            string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\qc\lang1049\b\f0 {Common.Res.CognationWindow_Locus}
\cell {Common.Res.LocusWindow_Freq}
\cell {Common.Res.CompareWindow_Formula}
\cell {Common.Res.CompareWindow_Result} \b0
\cell\row
";
            StringBuilder sb = new StringBuilder(header);
            foreach (ComputeRow item in computeTable.Items.Where(n => n.obj1?.ToString() != "Last"))
            {
                sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\fs23\b\ql {item.Locus.Name}\b0\cell 
\pard\intbl\qc {item.Freq}\cell
\pard\intbl\sb100\sa100\qc {item.DirectFormula}\cell
\pard\intbl\qc\cf1 {item.DirectResult:E3}\cell\row
");
            }

            sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\qc {computeTable.Items.Last().DirectResult:E3}\b0\cell\row
");

            return sb.ToString();
        }
    }
}
