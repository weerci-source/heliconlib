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
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Метод расчета Двое детей и два предполагаемых родителя (P) — [1] стр. 41
    /// </summary>
    public class CCAA : IComputeMethod
    {
        public CCAA()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_child_alleged_alleged;
            Type = RC.TypeOfCompute.r_child_child_alleged_alleged;
            Ord = RC.Ord.CCAA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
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

                    // Получаем локусы детей и предполагаемых родителей
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + item.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + l1.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель 1: " + l2.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель 2: " + l3.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    // Генотип известного и предполагаемых родитей должны содрежать аллели каждого из детей
                    List<string> child = new List<string>();
                    if (!RC.ConsistOfParent(new List<Locus> { l2, l3 }, new List<Locus> { item, l1 }, child))
                    {
                        ct.Reason = new List<string> { string.Format(PluggersRes.error_locus_analitics_7, child.Aggregate((n, next) => $"{n} {next}")) };
                        return;
                    }

                    // Отмечаем общие аллели
                    RC.SetIsMatchedRelative(item.Allelies.Concat(l1.Allelies), l2.Allelies.Concat(l3.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder()
                    };


                    /*
                     В случае, когда генотипы двух детей в исследуемом локусе совпадают, определение вероятности случайного совпадения генетических
                     признаков проводят так же, как и для случая, когда устанавливается родство между одним ребенком и парой предполагаемых родителей
                     */
                    if (RC.IsEqualAllele(new List<List<Allele>> { row.Zero, row.First }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l2.Allelies.AlleleOrder(),
                            Second = l3.Allelies.AlleleOrder()
                        };

                        Debug.WriteLine(item.Name);
                        Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 1: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 2: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("");

                        CAA.CAA_P(row);

                        row.Zero = item.Allelies.AlleleOrder();
                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                        row.Third = l3.Allelies.AlleleOrder();

                    }
                    else
                    {
                        Debug.WriteLine(item.Name);
                        Debug.WriteLine("Ребенок 1: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Ребенок 2: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 1: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 2: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("");

                        CCAA_P(row);
                    }

                    Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    Debug.WriteLine($"Freuqency: {row.Freq}");
                    Debug.WriteLine($"Total result: {ct.Direct}");
                    Debug.WriteLine("");

                    ct.Add(row);

                }
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CCAA_P(ComputeRow row)
        {
            GC cc = new GC(row.Zero, row.First);
            switch (cc.CompareResult)
            {
                case CCR.GM_NOT_EQUAL:
                    {
                        string f1 = ComputeOut.P_GT(cc.First[0], cc.Second[0], out double res);
                        row.DirectFormula = $"{f1} * {f1}";
                        row.DirectResult = res * res;

                        row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.Second[0] }, lc.OutFormat.Rtf);
                        break;
                    }
                case CCR.GM_GT_NOT_INTERSECT:
                    {
                        //2 × 2pa pb × 2pa pс
                        string f1 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[0], out double res);
                        string f2 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[1], out double res1);
                        row.DirectFormula = $"2 * {f1} * {f1}";
                        row.DirectResult = 2 * res * res1;

                        row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0], cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);
                        break;
                    }
                case CCR.GM_GT_INTERSECT:
                    {
                        // 2pa(2 – pa) × 2pa pb – 2pa pb × 2pa pb
                        string f1 = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res);
                        string f2 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.Diff[0], out double res1);
                        row.DirectFormula = $"2 * {f1} * {f2} - {f2} * {f2}";
                        row.DirectResult = (2 * res * res1) - (res1 * res1);

                        row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0], cc.Diff[0] }, lc.OutFormat.Rtf);
                        break;
                    }
                case CCR.GT_INTERSECT:
                    {
                        string f1 = ComputeOut.P_GA(cc.Common[0], out double res);
                        string f2 = ComputeOut.P_GT(cc.Diff[0], cc.Diff[1], out double res1);
                        string f3 = ComputeOut.P_GT(cc.First[0], cc.First[1], out double res2);
                        string f4 = ComputeOut.P_GT(cc.Second[0], cc.Second[1], out double res3);

                        row.DirectFormula = $"2 * {f1} * {f2} + 2 * {f3} * {f4}";
                        row.DirectResult = (2 * res * res1) + 2 * (res2 * res3);

                        row.Freq = ComputeOut.Freq(row.Zero.Union(row.First, new AlleleIdNameComparer()).ToList(), lc.OutFormat.Rtf);
                        break;
                    }
                case CCR.GT_NOT_INTERSECT:
                    {
                        string f1 = ComputeOut.P_GT(row.Zero[0], row.First[1], out double res);
                        string f2 = ComputeOut.P_GT(row.Zero[1], row.First[0], out double res1);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res2);
                        string f4 = ComputeOut.P_GT(row.Zero[1], row.First[1], out double res3);

                        row.DirectFormula = $"2 * {f1} * {f2} + 2 * {f3} * {f4}";
                        row.DirectResult = (2 * res * res1) + 2 * (res2 * res3);

                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], row.First[0], row.First[1] }, lc.OutFormat.Rtf);
                        break;
                    }
                default:
                    break;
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
                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
                .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
                .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile.Name)
                );
        }
    }
}
