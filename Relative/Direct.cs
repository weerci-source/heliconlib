using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using lc = LiteGL.Compute;

namespace Relative
{
    /// <summary>
    /// Метод расчета - прямая идентификация (вероятность случайного совпадения)
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class Direct : IComputeMethod
    {
        public Direct()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields.Hide(new ComputeFields[] { ComputeFields.First, ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth,
                ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = Common.Res.ProfileWindow_DirectIdentification;
            Type = RelativeCommon.Type.r_direct;
            Ord = RelativeCommon.Ord.DIREC_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
            };
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(1).Select(n => new Profile(n.Profile)).ToList();

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)) != string.Empty)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf)
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты: " + row.Zero.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));
                    
                    /*  N   |   Ребенок |  Формула 
                        1   |   aa      |   pa*pa     
                        2   |   ab      |  2*pa*pb
                    */
                    if (row.Zero.Count() == 1) // Гомозиготный локус
                    {
                        row.DirectFormula = ComputeOut.P_GM(row.Zero.ElementAt(0), out double res);
                        row.DirectResult = res;
                    }
                    else // Гетерозиготный локус
                    {
                        row.DirectFormula = ComputeOut.P_GT(row.Zero.ElementAt(0), row.Zero.ElementAt(1), out double res);
                        row.DirectResult = res;
                    }

                    Debug.WriteLine($"Direct result: {row.DirectResult:E3}");
                    Debug.WriteLine($"Total result: {ct.Direct:E3}");
                    Debug.WriteLine($"1/direct: {ct.InvertDirect:E3}");
                    Debug.WriteLine("");

                    ct.Add(row);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);

                }
                
            }
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);
            ct.Add(new ComputeRow
            {
                Locus = new Locus { Name = Common.Res.CompareWindow_Total },
                DirectResult = ct.Direct,
                IsTotal = true,
                obj1 = "Last",
            });
            ct.Add(new ComputeRow
            {
                Locus = new Locus { Name = Common.Res.CompareWindow_Inverse },
                DirectResult = ct.InvertDirect,
                IsTotal = true,
                obj1 = "Last",
            });
        }

        public override void Report(ComputeTable ct)
        {
            string text = Fb.Dictionary.LoadReportTemplate(Type);

            new ReportToWord().Upload(text?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile.Name));
        }

        /// <summary>
        /// Прямой метод расчета для метода: Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        private void calc_P(ComputeRow row)
        {
            /*  
               N   |   Ребенок(C)  |   Родитель(R) |   Формула 
               1   |   aa          |   an          |   pa*(2 – pa)       
               2   |   ab          |   an или bn   | (pa+pb)*(2-(pa+pb)) 
            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {

                row.DirectResult = pa * (2 - pa);
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectResult = (pa + pb) * (2 - (pa + pb));
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }

        /// <summary>
        /// Отношение вероятностей для метода расчета - Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        private void calc_R(ComputeRow row)
        {
            /*  Методичка стр. 57.
             *  Две гипотезы:
             *  1. Родителями являются предполагаемый родитель и неизвестное лицо
             *  2. Родителями являются два неизвестных лица

                aa  | an    | pa(2 – pa)                    | (pa(2 – pa))^2
                ab  | an    | pb(2 – pb)                    | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                ab  | ab    | (pa + pb) × (2 – (pa + pb))   | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb

            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectResult = pa * (2 - pa);
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);

                row.ReversResult = Math.Pow(pa * (2 - pa), 2);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), null);

                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);

            }
            else // Локус гетерозиготный
            {
                if (row.Zero.Except(row.First, new AlleleNameComparer()).Count() == 0)
                {
                    // Гетерозиготные  аллели у родителя и ребенка совпадают
                    row.DirectResult = (pa + pb) * (2 - (pa + pb));
                    row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                }
                else
                {
                    row.DirectResult = pa * (2 - pa);
                    row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                }

                row.ReversResult = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), row.Zero.ElementAt(1));

                row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);

            }
        }
    }
}

