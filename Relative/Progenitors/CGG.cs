using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Core.Extensions;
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
    /// Проверяемое лицо, предполагаемые бабушка и дедушка (LR) — [1] стр.103
    /// </summary>
    public class CGG : IComputeMethod
    {
        public CGG()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_allaged_grandf_grandm;
            Type = RelativeCommon.TypeOfCompute.r_checked_person_allaged_grandf_grandm;
            Ord = RelativeCommon.Ord.CG_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name}
            };
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(3).Select(n => new Profile(n.Profile)).ToList();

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

                    // Получаем локусы прародителей 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));


                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    CGG_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CGG_LR(ComputeRow row)
        {
            GenotypeComparer cc1 = new GenotypeComparer(row.Zero, row.First);
            GenotypeComparer cc2 = new GenotypeComparer(row.First, row.Second);

            if (Locus.IsGM(row.Zero))
            {
                if (cc1.CompareResult.In(CCR.GM_EQUAL))
                {
                    // pa(2 – pa)
                    row.DirectFormula = ComputeOut.P_GA(row.Zero[0], out double res);
                    row.DirectResult = res;

                    // Revers formula (pa(2 – pa))^2
                    row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res1);
                    row.ReversResult = res1 * res1;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                }
                else if (cc1.CompareResult.In(CCR.GM_GT_INTERSECT))
                {
                    if (cc2.CompareResult.In(CCR.GM_NOT_EQUAL, CCR.GM_GT_NOT_INTERSECT, CCR.GT_NOT_INTERSECT))
                    {
                        // 0,5pa(2 – pa)
                        row.DirectFormula = $"0,5 * {ComputeOut.P_GA(row.Zero[0], out double res)}";
                        row.DirectResult = res;


                    }
                    else
                    {
                        // 0,75pa(2 – pa)
                        row.DirectFormula = $"0,75 * {ComputeOut.P_GA(row.Zero[0], out double res)}";
                        row.DirectResult = res;
                    }

                    // Revers formula (pa(2 – pa))^2
                    row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res1);
                    row.ReversResult = res1 * res1;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                }
                else
                {
                    // 0
                    row.DirectFormula = "-";
                    row.DirectResult = 1;

                    // -
                    row.ReversFormula = "-";
                    row.ReversResult = 1;

                }
            }
            else // Генотип ребенка гетерозиготен
            {
                Allele b = Locus.DiffAllelies(cc1.GmGt.Item1, cc1.GmGt.Item2).ElementAtOrDefault(0);
                Allele a = Locus.CommonAllelies(cc1.GmGt.Item1, cc1.GmGt.Item2).ElementAtOrDefault(0);

                if (cc1.CompareResult.In(CCR.GM_GT_INTERSECT))
                {

                    if (cc2.CompareResult == CCR.GM_NOT_EQUAL)
                    {
                        // (pa + pb) × (2 – (pa + pb))
                        string f1 = ComputeOut.P_GA(a, out double res1);
                        row.DirectFormula = $"({ComputeOut.pn(a.Name)} + {ComputeOut.pn(b.Name)}) * {f1}";
                        row.DirectResult = (a.Freq + b.Freq) * res1;

                    }
                    else if (Locus.CommonAllelies(row.Second, row.Zero)[0] == b)
                    {
                        // pb(2 – pb) + 0,5 × (pa(2 – pa) – 2pa pb)
                        string f1 = ComputeOut.P_GA(b, out double res1);
                        string f2 = ComputeOut.P_GA(a, out double res2);
                        string f3 = ComputeOut.P_GT(a, b, out double res3);
                        row.DirectFormula = $"{f1} + 0,5 * ({f2} - {f3})";
                        row.DirectResult = res1 + 0.5 * (res2 - res3);
                    }
                    else
                    {
                        row.DirectFormula = ComputeOut.P_GA(a, out double res1);
                        row.DirectResult = res1;
                    }

                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
                    string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
                    string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[0], out double rres3);

                    row.ReversFormula = $"{ff1} * {ff2} - {ff3} * {ff3}";
                    row.ReversResult = rres1 * rres2 - rres3 * rres3;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                }
                else if (cc1.CompareResult.In(CCR.GT_EQUAL))
                {
                    if (cc2.CompareResult.In(CCR.GT_EQUAL))
                    {
                        // 0,75 × pa(2 – pa) + 0,75 × pb(2 – pb) – pa pb
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[0], out double res3);

                        row.DirectFormula = $"0,75 * {f1} + 0,75 * {f2} - {f3}";
                        row.DirectResult = 0.75 * res1 + 0.75 * res2 - res3;
                    }
                    else if (cc2.Common[0] == a)
                    {
                        // 0,75 × pb(2 – pb) + 0,5 ×(pa(2 – pa) – 2pa pb)
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[0], out double res3);

                        row.DirectFormula = $"0,75 * {f2} + 0,5 * {f1} - {f3}";
                        row.DirectResult = 0.75 * res2 + 0.5 * res1 - res3;
                    }
                    else
                    {
                        // 0,5 × pa(2 – pa) + 0,5 × pb(2 – pb)
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);

                        row.DirectFormula = $"0,5 * {f1} + 0,5 * {f2}";
                        row.DirectResult = 0.5 * res1 + 0.5 * res2;
                    }

                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
                    string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
                    string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double rres3);

                    row.ReversFormula = $"{ff1} * {ff2} - {ff3} * {ff3}";
                    row.ReversResult = rres1 * rres2 - rres3 * rres3;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                }
                else if (cc1.CompareResult.In(CCR.GT_INTERSECT))
                {
                    if (cc2.CompareResult.In(CCR.GT_EQUAL))
                    {
                        // 0,75pb(2 – pb)
                        string f1 = ComputeOut.P_GA(row.Zero[1], out double res1);
                        
                        row.DirectFormula = $"0,75 * {f1}";
                        row.DirectResult = 0.75 * res1;

                    };
                    if (Locus.DiffAllelies(row.Second, cc1.Diff).Count() == 0)
                    {
                        // 0,5 × pa(2 – pa) + 0,5 × (pb(2 – pb) – pa pb)
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);

                        row.DirectFormula = $"0,5 * {f1} + 0,5 * ({f2} - {f3})";
                        row.DirectResult = 0.5 * res1 + 0.5 * (res2 - res3);
                    }
                    else
                    {
                        // 0,5pb(2 – pb)
                        row.DirectFormula = $"0,5 * ({ComputeOut.P_GA(row.Zero[1], out double res)})";
                        row.DirectResult = 0.5 * res;
                    }

                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
                    string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
                    string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[0], out double rres3);

                    row.ReversFormula = $"{ff1} * {ff2} - {ff3} * {ff3}";
                    row.ReversResult = rres1 * rres2 - rres3 * rres3;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                }
                else
                {
                    // 0
                    row.DirectFormula = "-";
                    row.DirectResult = 1;

                    // -
                    row.ReversFormula = "-";
                    row.ReversResult = 1;
                }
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
