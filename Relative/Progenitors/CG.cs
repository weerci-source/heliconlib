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

namespace Relative.Progenitors
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Проверяемое лицо и предполагаемая бабушка (дедушка) (LR) — [1] стр.98
    /// </summary>
    public class CG : IComputeMethod
    {
        public CG()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_allaged_progenitor;
            Type = RelativeCommon.TypeOfCompute.r_checked_person_allaged_progenitor;
            Ord = RelativeCommon.Ord.CG_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name}
            };
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(2).Select(n => new Profile(n.Profile)).ToList();

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)).Count() != 0)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы прародителя 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies, l1.Allelies);

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    CG_P(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CG_P(ComputeRow row)
        {
            GenotypeComparer cc = new GenotypeComparer(row.Zero, row.First);
            if (Locus.IsGM(row.Zero))
            {
                switch (cc.CompareResult)
                {
                    case GenotypeCompareResult.GM_EQUAL:
                        {
                            // pa(2 – pa)
                            row.DirectFormula = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res);
                            row.DirectResult = res;

                            break;
                        }
                    case GenotypeCompareResult.GM_NOT_EQUAL:
                    case GenotypeCompareResult.GM_GT_NOT_INTERSECT:
                        {
                            // pa × (pa(2 – pa)
                            string f1 = ComputeOut.P_GA(row.Zero[0], out double res);
                            row.DirectFormula = $"{ComputeOut.pn(row.Zero[0].Name)} * ({f1})";
                            row.DirectResult = row.Zero[0].Freq * res;

                            break;
                        }
                    case GenotypeCompareResult.GM_GT_INTERSECT:
                        {
                            // (0,5 + 0,5pa) × (pa(2 – pa)
                            string f1 = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res);
                            row.DirectFormula = $"(0,5 + 0,5{ComputeOut.pn(cc.GmGt.Item1[0].Name)}) * {f1})";
                            row.DirectResult = (0.5 + 0.5 * cc.GmGt.Item1[0].Freq) * res;
                            break;
                        }
                    default:
                        break;
                }

                // Revers formula (pa(2 – pa))^2
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res1);
                row.ReversResult = res1 * res1;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

            }
            else
            {
                switch (cc.CompareResult)
                {
                    case GenotypeCompareResult.GM_GT_INTERSECT:
                        {
                            // pb(2 – pb) + pb × (pa(2 – pa) – 2pa pb)
                            string f1 = ComputeOut.P_GA(cc.Diff[0], out double res1);
                            string f2 = ComputeOut.P_GA(cc.Common[0], out double res2);
                            string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);

                            row.DirectFormula = $"{f1} + {ComputeOut.pn(cc.Diff[0].Name)} * {f2} - {f3}";
                            row.DirectResult = (res2 + cc.Diff[0].Freq) * (res1 - res3);
                            break;
                        }
                    case GenotypeCompareResult.GT_EQUAL:
                        {
                            // (0,5 + 0,5pa) × pb (2 – pb) + (0, 5 + 0, 5pb) ×pa(2 – pa) – 0,5(pa + pb) × 2pa pb
                            string pa = ComputeOut.pn(row.Zero[0].Name);
                            double pa_r = row.Zero[0].Freq;

                            string pb = ComputeOut.pn(row.Zero[1].Name);
                            double pb_r = row.Zero[1].Freq;

                            string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                            string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                            string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                            row.DirectFormula = $"(0,5 + 0,5{pa}) * {f2} + (0,5 + 0,5{pb}) * {f1} - 0,5({pa} + {pb}) * {f3}";
                            row.DirectResult = (0.5 + 0.5 * pa_r) * res2 + (0.5 + 0.5 * pb_r) * res1 - 0.5 * pa_r + pb_r * res3;

                            break;
                        }
                    case GenotypeCompareResult.GT_INTERSECT:
                        {
                            // (0,5 + 0,5pa) × pb (2 – pb) + pb × pa(2 – pa) – 0,5pb × 2pa pb
                            string pa = ComputeOut.pn(row.Zero[0].Name);
                            double pa_r = row.Zero[0].Freq;

                            string pb = ComputeOut.pn(row.Zero[1].Name);
                            double pb_r = row.Zero[1].Freq;

                            string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                            string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                            string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                            row.DirectFormula = $"(0,5 + 0,5{pa}) * {f2} + {pb} * {f1} - 0.5{pb} * {f3}";
                            row.DirectResult = (0.5 + 0.5 * pa_r) * res2 + pb_r * res1 - 0.5 * pb_r * res3;
                            break;
                        }
                    case GenotypeCompareResult.GT_NOT_INTERSECT:
                    case GenotypeCompareResult.GM_GT_NOT_INTERSECT:
                        {
                            // pa × pb(2 – pb) + pb × pa(2 – pa)
                            string pa = ComputeOut.pn(row.Zero[0].Name);
                            double pa_r = row.Zero[0].Freq;

                            string pb = ComputeOut.pn(row.Zero[1].Name);
                            double pb_r = row.Zero[1].Freq;
                            
                            string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                            string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);

                            row.DirectFormula = $"{pa} * {f2} + {pb} * {f1}";
                            row.DirectResult = pa_r * res2 + pb_r * res1;
                            break;
                        }
                    default:
                        break;
                }

                // Revers formula 2 * pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                string r1 = ComputeOut.P_GA(cc.First[0], out double rres1);
                string r2 = ComputeOut.P_GA(cc.First[1], out double rres2);
                string r3 = ComputeOut.P_GT(cc.First[0], cc.First[1], out double rres3);

                row.ReversFormula = $"2 * {r1} * {r2} - 2 * {r3} * {r3}";
                row.ReversResult = (2 * rres1 * rres2) - (2 * rres3 * rres3);

                row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.First[1] }, lc.OutFormat.Rtf);
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            ct.Add(new ComputeRow
            {
                Locus = new Locus { Name = Common.Res.CompareWindow_Total },
                DirectResult = ct.Direct,
                ReversResult = ct.Reverse,
                IsTotal = true,
                obj1 = "Last",
            });
            ct.Add(new ComputeRow
            {
                Locus = new Locus { Name = Common.Res.CompareWindow_ResultLR_1 },
                DirectResult = 0,
                ReversResult = ct.LR,
                IsTotal = true,
                obj1 = "Last",
            });
        }

        public override void Report(ComputeTable ct)
        {
            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
            return;
        }
    }
}
