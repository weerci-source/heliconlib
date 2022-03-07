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
    /// Двое детей, один известный и один предполагаемый родитель стр. 31
    /// </summary>
    public class CCKA : IComputeMethod
    {
        public CCKA()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_known_parent_name;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth });
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_child_known_alleged;
            Type = RelativeCommon.TypeOfCompute.r_child_child_known_alleged;
            Ord = RelativeCommon.Ord.CCKA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_known_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        public override void Compute(ComputeTable ct)
        {
            base.Compute(ct);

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

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по первому ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы второго ребенка, известного и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));
                    
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    // Генотип известного и предполагаемых родитей должны содрежать аллели каждого из детей
                    List<string> child = new List<string>();
                    if (!RelativeCommon.ConsistOfParent(new List<Locus> { l2, l3 }, new List<Locus> { item, l1 }, child))
                    {
                        ct.Reason = new List<string> { string.Format(PluggersRes.error_locus_analitics_7, child.Aggregate((n, next) => $"{n} {next}")) };
                        return;
                    }

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies.Concat(l1.Allelies), l2.Allelies.Concat(l3.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Известный родитель: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Предполагаемый родитель: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    /*
                        В случае, когда генотипы двух детей в исследуемом локусе совпадают, определение вероятности случайного совпадения генетических
                        признаков проводят так же, как и для случая, когда устанавливается родство между одним ребенком, одним известным родителем и 
                        одним предполагаемым родителем.
                    */
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l2.Allelies.AlleleOrder(),
                            Second = l3.Allelies.AlleleOrder(),
                        };

                        CKA.CKA_P(row);

                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                        row.Third = l3.Allelies.AlleleOrder();

                    }
                    else
                        CCKA_P(row);

                    WrieToConsol(row);
                    ct.Add(row);
                }
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        private void WrieToConsol(ComputeRow row)
        {
            Debug.WriteLine($"Direct formula: {row.DirectFormula}");
            Debug.WriteLine($"Direct result: {row.DirectResult}");
            Debug.WriteLine($"Freuqency: {row.Freq}");
            Debug.WriteLine("");
        }

        public static void CCKA_P(ComputeRow row)
        {
            GenotypeComparer cc = new GenotypeComparer(row.Zero, row.First);
            switch (cc.CompareResult)
            {
                case GenotypeCompareResult.GM_NOT_EQUAL:
                    {
                        row.DirectFormula = ComputeOut.P_GT(cc.First[0], cc.Second[0], out double res);
                        row.DirectResult = res;
                        row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.Second[0] }, lc.OutFormat.Rtf);

                        break;
                    }
                case GenotypeCompareResult.GM_GT_NOT_EQUAL:
                    {
                        // Находим общюю аллель с предполагаемым родителем для гетерозиготного ребенка
                        Allele a = Locus.CommonAllelies(cc.GmGt.Item2, row.Third).FirstOrDefault();

                        row.DirectFormula = ComputeOut.P_GT(cc.First[0], a, out double res);
                        row.DirectResult = res;
                        row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], a }, lc.OutFormat.Rtf);

                        break;
                    }
                case GenotypeCompareResult.GM_GT_INTERSECT:
                    {
                        // Если генотип гетерозиготного ребенка совпадает с генотипом известного родителя
                        if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { cc.GmGt.Item2, row.Second }))
                        {
                            row.DirectFormula = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0] }, lc.OutFormat.Rtf);
                        }
                        else
                        {
                            row.DirectFormula = ComputeOut.P_GT(cc.GmGt.Item2[0], cc.GmGt.Item2[1], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);
                        }
                        break;
                    }
                case GenotypeCompareResult.GT_NOT_EQUAL:
                    {
                        List<Allele> a = Locus.MinusAllelies(new List<IList<Allele>> { row.Zero, row.First }, new List<IList<Allele>> { row.Second });

                        row.DirectFormula = ComputeOut.P_GT(a[0], a[1], out double res);
                        row.DirectResult = res;
                        row.Freq = ComputeOut.Freq(new List<Allele> { a[0], a[1] }, lc.OutFormat.Rtf);

                        break;
                    }
                case GenotypeCompareResult.GT_INTERSECT:
                    {
                        Tuple<List<IEnumerable<Allele>>, List<IEnumerable<Allele>>> v = Locus.GetEqualDiffLocusEx(row.Second, new List<IList<Allele>> { row.Zero, row.First });
                        if (v.Item1.Count() > 0)
                        {
                            List<Allele> diff = Locus.DiffAllelies(row.Zero, row.First);
                            string f1 = ComputeOut.P_GT(v.Item2[0].ElementAt(0), v.Item2[0].ElementAt(1), out double res);
                            string f2 = ComputeOut.P_GT(diff[0], diff[1], out double res1);
                            row.DirectFormula = $"{f1} + {f2}";
                            row.DirectResult = res + res1;

                            row.Freq = ComputeOut.Freq(Locus.AllAllelies(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second }), lc.OutFormat.Rtf);
                        }
                        else
                        {
                            Allele a = cc.Common.FirstOrDefault(); // Общая аллель для детей
                            if (row.Second.Contains(a, new AlleleIdNameComparer())) // Если известный родитель имеет ту же общую аллель, что и общая для детей
                            {
                                List<Allele> al = Locus.DiffAllelies(row.First, row.Zero);
                                row.DirectFormula = ComputeOut.P_GT(al[0], al[1], out double res);
                                row.DirectResult = res;
                                row.Freq = ComputeOut.Freq(new List<Allele> { al[0], al[1] }, lc.OutFormat.Rtf);
                            }
                            else
                            {
                                row.DirectFormula = ComputeOut.P_GA(a, out double res);
                                row.DirectResult = res;
                                row.Freq = ComputeOut.Freq(new List<Allele> { a }, lc.OutFormat.Rtf);
                            }
                        }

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
            base.Report(ct);

            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                   .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                   .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                   .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                   .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                   .Replace(ReportToWord.D_P2, this.Profiles[2]?.Profile?.Name)
                   .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                   .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
            //new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_ccka_p)?
            //    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
            //    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
            //    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
            //    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[3]?.Profile.Name));
        }
    }
}
