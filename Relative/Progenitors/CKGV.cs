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
    /// Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка (P) — [1] стр.51
    /// </summary>
    public class CKGV : IComputeMethod
    {
        public CKGV()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_known_parent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_verified_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_known_grand_verified;
            Type = RelativeCommon.TypeOfCompute.r_child_known_grand_verified;
            Ord = RelativeCommon.Ord.CKGV_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_known_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name},
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
            };
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(4).Select(n => new Profile(n.Profile)).ToList();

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

                    // Получаем локусы прародителя и родителя 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));


                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies).Concat(l3.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder()
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Известный родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Проверяемый родитель: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    CKGV_P(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CKGV_P(ComputeRow row)
        {
            Tuple<List<IList<Allele>>, List<IList<Allele>>> lcs = Locus.HaveGM(new List<IList<Allele>> { row.Zero, row.First, row.Second });
            if (lcs.Item1.Count > 0)
            {
                if (lcs.Item1.Count == 2) // Найдено два гомозиготных профиля
                {
                    if (!Locus.IsEqualAllele(new List<IEnumerable<Allele>> { lcs.Item1[0], lcs.Item1[1] }))
                    {
                        row.DirectFormula = ComputeOut.P_GT(lcs.Item1[0][0], lcs.Item1[1][0], out double res);
                        row.DirectResult = res;

                        row.Freq = ComputeOut.Freq(new List<Allele> { lcs.Item1[0][0], lcs.Item1[1][0] }, lc.OutFormat.Rtf);
                    }
                }
                else
                {
                    // Получаем локусы в которые входит гомозиготный аллель
                    var ls = Locus.GetIncludedAllele(lcs.Item1[0][0], new List<IList<Allele>> { lcs.Item2[0], lcs.Item2[1] });
                    if (ls.Item1.Count == 2) // Алель гомозиготного локуса присутствует в гетерозиготных аллелях
                    {
                        row.DirectFormula = ComputeOut.P_GA(lcs.Item1[0][0], out double res);
                        row.DirectResult = res;

                        row.Freq = ComputeOut.Freq(new List<Allele> { lcs.Item1[0][0] }, lc.OutFormat.Rtf);
                    }
                    else
                    {
                        string f1 = ComputeOut.P_GT(lcs.Item1[0][0], ls.Item2[0][0], out double res);
                        string f2 = ComputeOut.P_GT(lcs.Item1[0][0], ls.Item2[0][1], out double res1);
                        row.DirectFormula = $"{f1} + {f2}";
                        row.DirectResult = res + res1;

                        row.Freq = ComputeOut.Freq(new List<Allele> { lcs.Item1[0][0], ls.Item2[0][0], ls.Item2[0][1] }, lc.OutFormat.Rtf);
                    }
                }
            }
            else // Только гетерозиготные локусы
            {
                GenotypeComparer cc = new GenotypeComparer(row.Zero, row.Second);
                // Если генотипы ребенка и известного родителя совпадают
                if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }))
                {
                    switch (cc.CompareResult)
                    {
                        case GenotypeCompareResult.GM_GT_INTERSECT:
                            {
                                // pa(2 – pa)
                                row.DirectFormula = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res);
                                row.DirectResult = res;

                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0] }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GT_EQUAL:
                            {
                                //(pa + pb) × (2 – (pa + pb))
                                row.DirectFormula = ComputeOut.P_CAP(cc.First[0], cc.First[1], out double res);
                                row.DirectResult = res;
                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.First[1] }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GT_INTERSECT:
                            {
                                //pa(2 – pa) + 2pb pc
                                string f1 = ComputeOut.P_GA(cc.Common[0], out double res1);
                                string f2 = ComputeOut.P_GT(cc.Diff[0], cc.Diff[1], out double res2);
                                row.DirectFormula = $"{f1} + {f2}";
                                row.DirectResult = res1 + res2;
                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.Common[0], cc.Diff[0], cc.Diff[1] }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GM_GT_NOT_INTERSECT:
                            {
                                //2pa pc + 2pb pc
                                string f1 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[0], out double res1);
                                string f2 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[1], out double res2);
                                row.DirectFormula = $"{f1} + {f2}";
                                row.DirectResult = res1 + res2;
                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0], cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GT_NOT_INTERSECT:
                            {
                                // 2pa pc + 2pa pd + 2pb pc + 2pb pd
                                string f1 = ComputeOut.P_GT(cc.First[0], cc.Second[0], out double res1);
                                string f2 = ComputeOut.P_GT(cc.First[0], cc.Second[1], out double res2);
                                string f3 = ComputeOut.P_GT(cc.First[1], cc.Second[0], out double res3);
                                string f4 = ComputeOut.P_GT(cc.First[1], cc.Second[1], out double res4);
                                row.DirectFormula = $"{f1} + {f2} + {f3} + {f4}";
                                row.DirectResult = res1 + res2 + res3 + res4;
                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.First[1], cc.Second[0], cc.Second[1] }, lc.OutFormat.Rtf);
                                break;
                            }
                        default:
                            break;
                    }
                }
                else
                {
                    Allele a = Locus.CommonAllelies(row.Zero, row.First)[0];
                    Allele b = row.Zero.Where(n=>n != a).FirstOrDefault();
                    switch (cc.CompareResult)
                    {
                        case GenotypeCompareResult.GM_GT_INTERSECT:
                            {
                                // 2pa pb
                                row.DirectFormula = ComputeOut.P_GT(cc.Common[0], cc.Diff[0], out double res);
                                row.DirectResult = res;
                                row.Freq = ComputeOut.Freq(new List<Allele> { cc.Common[0], cc.Diff[0] }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GT_INTERSECT:
                            {
                                if (cc.Common[0].Equals(a)) // Если общая аллель для ребенка и известного родителя общая и для прародителя
                                {
                                    // 2pa pb + 2pb pc
                                    string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res1);
                                    string f2 = ComputeOut.P_GT(cc.Diff[0], cc.Diff[1], out double res2);
                                    row.DirectFormula = $"{f1} + {f2}";
                                    row.DirectResult = res1 + res2;
                                    row.Freq = ComputeOut.Freq(Locus.AllAllelies(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second }), lc.OutFormat.Rtf);
                                    
                                }
                                else
                                {
                                    //pb (2 – pb)
                                    row.DirectFormula = ComputeOut.P_GA(cc.Common[0], out double res);
                                    row.DirectResult = res;
                                    row.Freq = ComputeOut.Freq(new List<Allele> { cc.Common[0] }, lc.OutFormat.Rtf);
                                }
                                break;
                            }
                        case GenotypeCompareResult.GM_GT_NOT_INTERSECT:
                            {
                                // 2pb pc
                                row.DirectFormula = ComputeOut.P_GT(row.Third[0], row.Third[1], out double res);
                                row.DirectResult = res;
                                row.Freq = ComputeOut.Freq(new List<Allele> { row.Third[0], row.Third[1], }, lc.OutFormat.Rtf);
                                break;
                            }
                        case GenotypeCompareResult.GT_NOT_INTERSECT:
                            {
                                // 2pb pc + 2pb pd
                                string f1 = ComputeOut.P_GT(b, row.Third[0], out double res1);
                                string f2 = ComputeOut.P_GT(b, row.Third[1], out double res2);
                                row.DirectFormula = $"{f1} + {f2}";
                                row.DirectResult = res1 + res2;
                                row.Freq = ComputeOut.Freq(new List<Allele> { b, row.Third[0], row.Third[1], }, lc.OutFormat.Rtf);
                                break;
                            }
                        default:
                            break;
                    }

                }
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
            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                .Replace(ReportToWord.D_P2, this.Profiles[2]?.Profile?.Name)
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
        }
    }
}
