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
    /// Метод расчета - двое детей и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class TwoChildrenAlleged : IComputeMethod
    {
        public TwoChildrenAlleged()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);
            ComputeCommon.SetOptions(this, ComputeOptionType.LR);

            Caption = PluggersRes.r_child_child_alleged;
            Type = RelativeCommon.Type.r_child_child_alleged;
            Ord = RelativeCommon.Ord.CCA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        /// <summary>
        /// Два ребенка и один предполагаемый родитель Пособие стр. 62
        /// В случае, когда генотипы двух детей в исследуемом локусе совпадают, то определение вероятностей проводят так же, как и для 
        /// случая, когда устанавливается родство между одним ребенком и одним предполагаемым родителем.
        /// Когда генотипы детей различются возможны две гипотезы:
        /// 1. родителями детей являются предполагаемый родитель и неизвестное лицо
        /// 2. родителями детей являются два неизвестных лица.
        /// </summary>
        /// <param name="ct"></param>
        public override void Compute(ComputeTable ct)
        {

            // Проверка возможности проведения расчета
            if ((ct.Reason = ComputeCommon.CheckRelativeReason(this)) != string.Empty)
                return;

            ct.Clear();

            try
            {
                // Копирование профилей
                IEnumerable<Profile> profiles = Profiles.Where(n => n.Profile != null).Select(n => new Profile(n.Profile));

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы второго ребенка и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null)
                        continue;

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + item.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + l1.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + l2.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Генотип предполагаемого родителя должен содрежать аллели каждого из детей
                    if (!Locus.IncludeAnyAllelies(item.Allelies, l2.Allelies) || !Locus.IncludeAnyAllelies(l1.Allelies, l2.Allelies))
                    {
                        ct.Reason = PluggersRes.r_list_allele_error_1;
                        return;
                    }

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { l2.Allelies, item.Allelies, l1.Allelies });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder()
                    };

                    // Если аллели в локусе для обоих детей совпадают, то расчет ведется также как и для случая 
                    // ребенок - один предполагаемый родитель
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }))
                    {
                        CommonMethods.CA_R(row);
                    }
                    else
                    {
                        GenotypeComparer cc = new GenotypeComparer(item, l1);

                        switch (cc.CompareResult)
                        {
                            case GenotypeCompareResult.GM_NOT_EQUAL: {
                                    Debug.WriteLine("GM_NOT_EQUAL");
                                    // 2 * pa * pb
                                    row.DirectFormula = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res);
                                    row.DirectResult = res;

                                    // 2 * pa * pb * 2 * pa * pb
                                    row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                                    row.ReversResult = res * res;
                                }
                                break;
                            case GenotypeCompareResult.GT_NOT_EQUAL: {
                                    Debug.WriteLine("GT_NOT_EQUAL");
                                    // 2pp за ислкючением родительских
                                    List<Allele> a = Locus.MinusAllelies(new List<IList<Allele>> { row.Second }, new List<IList<Allele>> { row.Zero, row.First });
                                    row.DirectFormula = ComputeOut.P_GT(a[0], a[1], out double res);
                                    row.DirectResult = res;

                                    // a b
                                    // c d
                                    //  => 2 * 2ac * 2ad + 2 * 2bc * 2bd
                                    string f1 = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res1);
                                    string f2 = ComputeOut.P_GT(row.Zero[0], row.First[1], out double res2);
                                    string f3 = ComputeOut.P_GT(row.Zero[1], row.First[0], out double res3);
                                    string f4 = ComputeOut.P_GT(row.Zero[1], row.First[1], out double res4);

                                    row.ReversFormula = $"2 * {f1} * {f2} + 2 * {f3} * {f4}";
                                    row.ReversResult = 2 * res1 * res2 + 2 * res3 * res4;
                                }
                                break;
                            case GenotypeCompareResult.GM_GT_INTERSECT: {
                                    Debug.WriteLine("GM_GT_INTERSECT");
                                    var gm = cc.GmGt.Item1.Allelies;
                                    var gt = cc.GmGt.Item2.Allelies;

                                    string f1 = ComputeOut.P_GA(gm[0], out double res);
                                    string f2 = ComputeOut.P_GT(gt[0], gt[1], out double res1);

                                    // 2 * pa(2 – pa) × 2pa pb – 2pa pb × 2pa pb
                                    row.ReversFormula = $"2 * {f1} * {f2} - {f2} * {f2}";
                                    row.ReversResult = (2 * res * res1) - (res1 * res1);

                                    // При совпадаении гетерозиготных - p(2-p) по гомозиготному, при несовпадении - 2papb - по гетерозиготному
                                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { gt, row.Second }))
                                    {
                                        row.DirectFormula = f1;
                                        row.DirectResult = res;
                                    }
                                    else
                                    {
                                        row.DirectFormula = f2;
                                        row.DirectResult = res1;
                                    }
                                }
                                break;
                            case GenotypeCompareResult.GM_GT_NOT_EQUAL: {
                                    Debug.WriteLine("GM_GT_NOT_EQUAL");
                                    var gm = cc.GmGt.Item1.Allelies;
                                    var gt = cc.GmGt.Item2.Allelies;

                                    // 2pp за исключением родительского ( всегда не гомозиготного)
                                    List<Allele> a = Locus.MinusAllelies(new List<IList<Allele>> { gt }, new List<IList<Allele>> { row.Second });

                                    row.DirectFormula = ComputeOut.P_GT(a[0], a[1], out double res);
                                    row.DirectResult = res;

                                    // a b
                                    // c c
                                    //  => 2 * 2ac * 2bc
                                    string f1 = ComputeOut.P_GT(gt[0], gm[0], out double res1);
                                    string f2 = ComputeOut.P_GT(gt[1], gm[0], out double res2);

                                    row.ReversFormula = $"2 * {f1} * {f2}";
                                    row.ReversResult = 2 * res1 * res2;

                                }
                                break;
                            case GenotypeCompareResult.GT_INTERSECT: {
                                    Debug.WriteLine("GT_INTERSECT");
                                    string f1 = $"2 * {ComputeOut.P_GA(cc.Common[0], out double res)} ()"; //2pa(2 – pa)
                                    string f2 = $"{ComputeOut.P_GT(cc.Diff[0], cc.Diff[1], out double res1)} ()"; //2pb pс 
                                    string f3 = $"{ComputeOut.P_GT(cc.Common[0], cc.Diff[0], out double res2)} ()"; //2pa pb 
                                    string f4 = $"{ComputeOut.P_GT(cc.Common[0], cc.Diff[1], out double res3)} ()"; //2pa pс 

                                    // 2pa(2 – pa) × 2pb pс + 2×2pa pb × 2pa pс
                                    row.ReversFormula = $"{f1} * {f2} + 2 * {f3} * {f4}";
                                    row.ReversResult = (2 * res * res1) + (2 * res2 * res3);

                                    double rd;

                                    // Если родитель и оба ребенка имеют общий аллель
                                    if (Locus.IncludeAnyAllelies(cc.Common, row.Second))
                                    {
                                        if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Second, row.Zero }))
                                        {
                                            row.DirectFormula = $"{f4} + {f2}";
                                            row.DirectResult = res3 + res1;
                                        } 
                                        else if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Second, row.First }))
                                        {
                                            row.DirectFormula = $"{f3} + {f2}";
                                            row.DirectResult = res2 + res1;
                                        }
                                        else
                                        {
                                            row.DirectFormula = $"{f2}";
                                            row.DirectResult = res1;
                                        };
                                    }
                                    else
                                    {
                                        row.DirectFormula = ComputeOut.P_GA(cc.Common[0], out res);
                                        row.DirectResult = res;
                                    }
                                }
                                break;
                        }
                    }
                    
                    row.Freq = ComputeOut.Freq(Locus.AllAllelies(new List<IList<Allele>> { row.Zero, row.First, row.Second }), lc.OutFormat.Rtf);

                    Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
                    Debug.WriteLine($"Freuqency: {row.Freq}");
                    Debug.WriteLine("");

                    ct.Add(row);

                }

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
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }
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
