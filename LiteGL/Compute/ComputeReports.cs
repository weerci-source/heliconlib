using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Linq;
using System.Text;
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
                    cm.Report(computeTable);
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
                    cm.Report(computeTable);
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

        public static string getTableBlend(ComputeTable computeTable, IComputeMethod cm)
        {
            StringBuilder sb = new StringBuilder();
            if (computeTable.Items.Count > 0 && ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR)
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
                sb.Append(header);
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
\pard\intbl\sb100\sa100\qc {RtfExcelOut.DoubletoString(item.DirectResult)}\cell
\pard\intbl\sb100\sa100\qc {RtfExcelOut.DoubletoString(item.ReversResult)}
\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\pard\intbl\qc {computeTable.Direct:E3}\cell
\qc {RtfExcelOut.DoubletoString(computeTable.Reverse)}\b0\cell\row
");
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
                sb.Append(header);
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
\pard\intbl\qc\cf1 {RtfExcelOut.DoubletoString(item.DirectResult)}\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\qc {RtfExcelOut.DoubletoString(computeTable.Direct)}\b0\cell\row
");
            }
            return sb.ToString();
        }

        public static string getTableCognation(ComputeTable computeTable, IComputeMethod cm)
        {
            return getTableBlend(computeTable, cm);
        }

        public static string getTablePP(ComputeTable computeTable)
        {
            string getAlleleName(Locus locus, int cellIdx, int i = 0)
            {
                if (locus.Allelies.Count == 1)
                    return cellIdx == 1 ? locus.Allelies[0].Name : PluggersRes.main_no;
                else
                    return cellIdx == 1 ? PluggersRes.main_no : locus.Allelies[i].Name;
            }

            string getAlleleFreq(Locus locus, int cellIdx, int i = 0)
            {
                if (locus.Allelies.Count == 1)
                    return cellIdx == 2 ? locus.Allelies[0].Freq.ToString("0.0000") : "0,0000";
                else
                    return cellIdx == 2 ? "0,0000" : locus.Allelies[i].Freq.ToString("0.0000");
            }

            StringBuilder sb = new StringBuilder();
            foreach (ComputeRow item in computeTable.Items.Where(n => n.obj1?.ToString() != "Last"))
            {
                bool gm = item.Locus.Allelies.Count == 1;
                sb.Append($@"{{\trowd
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1276
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2410
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx4192
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5383
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6379
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx7934
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9072
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10498
\pard\intbl\fs23\qc {item.Locus.Name}\cell 
\pard\intbl\fs23\qc {getAlleleName(item.Locus, 1)}\cell 
\pard\intbl\fs23\qc {getAlleleFreq(item.Locus, 2)}\cell 
\pard\intbl\fs23\qc {item.Locus.Name}\cell
\pard\intbl\fs23\qc {getAlleleName(item.Locus, 4)}\cell
\pard\intbl\fs23\qc {getAlleleFreq(item.Locus, 5)}\cell 
\pard\intbl\fs23\qc {getAlleleName(item.Locus, 6, 1)}\cell
\pard\intbl\fs23\qc {getAlleleFreq(item.Locus, 7, 1)}\cell
\row}}");
            }

            return sb.ToString();

        }
    }
}
