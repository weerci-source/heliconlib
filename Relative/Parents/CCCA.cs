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
    /// Трое детей и один предполагаемый родитель (P)  стр. 25
    /// Трое детей и один предполагаемый родитель (LR) стр. 68
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class CCCA : IComputeMethod
    {
        public CCCA()
        {
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _P[ComputeFields.First].Caption = PluggersRes.r_child;
            _P[ComputeFields.Second].Caption = PluggersRes.r_child;
            _P[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            _P[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            _P[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            _P.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_child;
            _LR[ComputeFields.Second].Caption = PluggersRes.r_child;
            _LR[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            _LR[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            _LR[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            _LR.Hide(new ComputeFields[] { ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR }, true);
            ComputeCommon.SetOptions(this, ComputeOptionType.P);

            Caption = PluggersRes.r_child_child_child_alleged;
            Type = RC.TypeOfCompute.r_child_child_child_alleged;
            Ord = RC.Ord.CCCA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        private readonly Fields _P;
        private readonly Fields _LR;

        public override Fields Fields
        {
            get
            {
                Fields res = ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P ? _P : _LR;
                return res;
            }
        }


        /// <summary>
        /// Трое детей и один предполагаемый родитель Пособие стр. 68
        /// Когда генотипы трех детей в исследуемом локусе совпадают, определение вероятностей проводят так же, как и в случаях, когда
        /// устанавливается родство между одним ребенком и одним предполагаемым родителем.
        /// Возможны следующие гипотезы:
        /// 1. родителями детей являются предполагаемый родитель и неизвестное лицо
        /// 2. родителями детей являются два неизвестных лица
        /// </summary>
        /// <param name="ct"></param>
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

                // Проверка вомзожности появления текущего набора локусов у детей по локусам их родителей
                if ((ct.Reason = RC.CheckParentChildLocuses(profiles, this) ).Count() != 0)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы детей и предполагаемого родителя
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
                    Debug.WriteLine("Ребенок 3: " + l2.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + l3.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Генотип предполагаемого родителя должен содрежать аллели каждого из детей
                    // Генотип известного и предполагаемых родитей должны содрежать аллели каждого из детей
                    List<string> child = new List<string>();
                    if (!RC.ConsistOfParent(new List<Locus> { l3 }, new List<Locus> { item, l1, l2 }, child))
                    {
                        ct.Reason = new List<string> { string.Format(PluggersRes.error_locus_analitics_7, child.Aggregate((n, next) => $"{n} {next}")) };
                        return;
                    }

                    // Отмечаем общие аллели
                    RC.SetIsMatchedRelative(item.Allelies.Concat(l1.Allelies).Concat(l2.Allelies), l3.Allelies);

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder()
                    };

                    // Если аллели в локусе для всех детей совпадают, то расчет ведется также как и для случая 
                    // ребенок - один предполагаемый родитель
                    if (RC.IsEqualAllele(new List<List<Allele>> { row.Zero, row.First, row.Second }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l3.Allelies.AlleleOrder()
                        };
                        if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                            CA.CA_D(row);
                        else
                            CA.CA_LR(row);

                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                        row.Third = l3.Allelies.AlleleOrder();
                    }
                    // Если аллели двух из трех детей в локусе совпадают, то расчет ведется как и для случая 
                    // два ребенка и один предполагаемый родитель
                    else
                    {
                        Tuple<List<Locus>, List<Locus>> v = RC.GetEqualDiffAllele(item, l1, l2);

                        if (v.Item1.Count == 2) // Два ребенка совпадают
                        {
                            row = new ComputeRow
                            {
                                Locus = item,
                                Zero = v.Item1[0].Allelies.AlleleOrder(),
                                First = v.Item2[0].Allelies.AlleleOrder(),
                                Second = l3.Allelies.AlleleOrder()
                            };
                            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                                CCA.CCA_D(row);
                            else
                                CCA.CCA_R(row);

                            row.Zero = item.Allelies.AlleleOrder();
                            row.First = l1.Allelies.AlleleOrder();
                            row.Second = l2.Allelies.AlleleOrder();
                            row.Third = l3.Allelies.AlleleOrder();
                        }
                        else
                        {
                            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                                CCCA_D(row);
                            else
                                CCCA_R(row);
                        }
                    }

                    Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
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

        private void CCCA_D(ComputeRow row)
        {
            Tuple<List<List<Allele>>, List<List<Allele>>> l = RC.HaveGM(new List<List<Allele>> { row.Zero, row.First, row.Second });
            if (l.Item1.Count > 0) // Имеются в наличии гомозиготные локусы
            {
                if (l.Item1.Count == 2) // Имеется 2 гомозиготных локуса
                {
                    row.DirectFormula = ComputeOut.P_GT(l.Item1[0][0], l.Item1[1][0], out double res);
                    row.DirectResult = res;

                    row.Freq = ComputeOut.Freq(new List<Allele> { l.Item1[0][0], l.Item1[1][0] }, lc.OutFormat.Rtf);
                }
                else
                {
                    // Получаем локусы в которые входит гомозиготный аллель
                    var ls = RC.GetIncludedAllele(l.Item1[0][0], new List<List<Allele>> { l.Item2[0], l.Item2[1] });
                    if (ls.Item1.Count == 2) // Алель гомозиготного локуса присутствует в гетерозиготных аллелях
                    {
                        row.DirectFormula = ComputeOut.P_GA(l.Item1[0][0], out double res);
                        row.DirectResult = res;

                        row.Freq = ComputeOut.Freq(new List<Allele> { l.Item1[0][0] }, lc.OutFormat.Rtf);
                    }
                    else
                    {
                        string f1 = ComputeOut.P_GT(l.Item1[0][0], ls.Item2[0][0], out double res);
                        string f2 = ComputeOut.P_GT(l.Item1[0][0], ls.Item2[0][1], out double res1);
                        row.DirectFormula = $"{f1} + {f2}";
                        row.DirectResult = res + res1;

                        row.Freq = ComputeOut.Freq(new List<Allele> { l.Item1[0][0], ls.Item2[0][0], ls.Item2[0][1] }, lc.OutFormat.Rtf);
                    }
                }
            }
            else // Только гетерозиготные локусы
            {
                // Группируем аллели по количеству их вхождений в локусы
                var als = RC.GroupAllele(row.Zero.Concat(row.First).Concat(row.Second).ToList());
                /*
                    Группировка дает следующие возможные варианты:
                        1. 3 аллеля образуют двойные группы 2a 2b 2c
                        2. 3 аллеля образуют тройную группу и две одинарных 3a b d
                        3. 4 аллеля образуют две двойных и две одинарных группы 2a 2b c d

                    Ниже рассматриваются каждый из вариантов
                 */

                if (als[0].Item2 == 3) // Аллель входит во все локусы детей, случай 2
                {
                    row.DirectFormula = ComputeOut.P_GA(als[0].Item1, out double res);
                    row.DirectResult = res;

                    row.Freq = ComputeOut.Freq(new List<Allele> { als[0].Item1 }, lc.OutFormat.Rtf);
                    return;
                }

                if (als.Count == 3) //группа 3a b d отсеилась на предыдущем шаге 
                {
                    string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res);
                    string f2 = ComputeOut.P_GT(row.First[0], row.First[1], out double res1);
                    string f3 = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res2);

                    row.DirectFormula = $"{f1} + {f2} + {f3}";
                    row.DirectResult = res + res1 + res2;

                    var commonAllele = new List<Allele> { row.Zero[0], row.Zero[1], row.First[0], row.First[1], row.Second[0], row.Second[1] };

                    row.Freq = ComputeOut.Freq(commonAllele.Distinct(new AlleleIdNameComparer()).ToList(), lc.OutFormat.Rtf);
                    return;
                }

                if (als[0].Item2 == 2) // Аллель представлена в двух локусах
                {
                    // Получаем локусы, в которых представлена аллель
                    var lCommon = RC.GetIncludedAllele(als[0].Item1, new List<List<Allele>> { row.Zero, row.First, row.Second });

                    // Если локусы имеют 5 аллелей
                    if (RC.AllAllelies(new List<List<Allele>> { row.Zero, row.First, row.Second }.ToList()).Count() == 5)
                    {
                        string f1 = ComputeOut.P_GT(als[0].Item1, lCommon.Item2[0][0], out double res);
                        string f2 = ComputeOut.P_GT(als[0].Item1, lCommon.Item2[0][1], out double res1);
                        row.DirectFormula = $"{f1} + {f2}";
                        row.DirectResult = res + res1;

                        row.Freq = ComputeOut.Freq(new List<Allele> { als[0].Item1, lCommon.Item2[0][0], lCommon.Item2[0][1] }, lc.OutFormat.Rtf);
                    }
                    else
                    {
                        var lDiff = RC.DiffAllelies(lCommon.Item1[0], lCommon.Item1[1]);
                        string f1 = ComputeOut.P_GT(als[0].Item1, lCommon.Item2[0][0], out double res);
                        string f2 = ComputeOut.P_GT(als[0].Item1, lCommon.Item2[0][1], out double res1);
                        string f3 = ComputeOut.P_GT(lDiff[0], lDiff[1], out double res2);

                        row.DirectFormula = $"{f1} + {f2} + {f3}";
                        row.DirectResult = res + res1 + res2;

                        var commonAllele = new List<Allele> { als[0].Item1, lCommon.Item2[0][0], lCommon.Item2[0][1], lDiff[0], lDiff[1] };

                        row.Freq = ComputeOut.Freq(commonAllele.Distinct(new AlleleIdNameComparer()).ToList(), lc.OutFormat.Rtf);
                    };
                    return;
                }
            }
        }

        /// <summary>
        /// Расчет для трех детей и одного предполагаемого родителя
        /// </summary>
        /// <param name="row"></param>
        /// <exception cref="NotImplementedException"></exception>
        public static void CCCA_R(ComputeRow row)
        {
            // Если есть гомозиготные дети
            List<List<Allele>> locuses = new List<List<Allele>> { row.Zero, row.First, row.Second };
            List<List<Allele>> gm = locuses.Where(n => n.Count() == 1).ToList();
            switch (gm.Count())
            {
                case 1:
                    {
                        Allele a = gm.ElementAt(0).ElementAt(0); // Гомозиготный аллель
                        Allele b = RC.MinusAllelies(new List<List<Allele>> { row.Zero, row.First, row.Second}, new List<List<Allele>> { row.Third}).FirstOrDefault();

                        row.DirectFormula = ComputeOut.P_GT(a, b, out double res);
                        row.DirectResult = res;

                        Allele c = RC.AllAllelies(locuses).Except(new List<Allele>() { a, b }, new AlleleIdNameComparer()).FirstOrDefault();
                        row.ReversFormula = $"2 * {row.DirectFormula} * {ComputeOut.P_GT(a, c, out double res1)}";
                        row.ReversResult = 2 * res * res1;

                        row.Freq = ComputeOut.Freq(new List<Allele> { a, b, c }, lc.OutFormat.Rtf);
                    }
                    break;
                case 2:
                    {
                        Allele a = gm.ElementAt(0).ElementAt(0);
                        Allele b = gm.ElementAt(1).ElementAt(0);

                        row.DirectFormula = ComputeOut.P_GT(a, b, out double res);
                        row.DirectResult = res;

                        row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                        row.ReversResult = res * res;

                        row.Freq = ComputeOut.Freq(new List<Allele> { a, b }, lc.OutFormat.Rtf);
                    }
                    break;
                default: // Гомозиготных детей нет
                    {
                        Tuple<List<List<Allele>>, List<List<Allele>>> eq = RC.GetEqualDiffLocusEx(row.Third, new List<List<Allele>> { row.Zero, row.First, row.Second });
                        List<Allele> all = RC.AllAllelies(new List<List<Allele>> { row.Zero, row.First, row.Second, row.Third });

                        if (eq.Item1.Count > 0) // Если локус предполагаемого родителя совпадает с локусом одного из детей
                        {
                            string f1 = ComputeOut.P_GT(eq.Item2[0].ElementAt(0), eq.Item2[0].ElementAt(1), out double res);
                            string f2 = ComputeOut.P_GT(eq.Item2[1].ElementAt(0), eq.Item2[1].ElementAt(1), out double res1);

                            row.DirectFormula = $"{f1} + {f2}"; //2pa pb + 2pb pc
                            row.DirectResult = res + res1;

                            // 2 × 2pa pb × 2pb pс + 2 × 2pa pb × 2pa pc +2 × 2pa pс × 2pb pc
                            string f3 = ComputeOut.P_GT(eq.Item1[0].ElementAt(0), eq.Item1[0].ElementAt(1), out double res2); // 2pa pc

                            row.ReversFormula = $"2 * {f1} * {f2} + 2 * {f1} * {f3} + 2 * {f3} * {f2}";
                            row.ReversResult = 2 * res * res1 + 2 * res * res2 + 2 * res2 * res1;

                            row.Freq = ComputeOut.Freq(all, lc.OutFormat.Rtf);
                        }

                        else
                        {
                            List<Allele> alleles = RC.AllAllelies(new List<List<Allele>> { row.Zero, row.First, row.Second, row.Third });
                            
                            List<Allele> da = RC.MinusAllelies(new List<List<Allele>> { row.Zero, row.First, row.Second},
                                new List<List<Allele>> { row.Third});

                            row.DirectFormula = ComputeOut.P_GT(da[0], da[1], out double res);
                            row.DirectResult = res;

                            string f2 = ComputeOut.P_GT(alleles[0], alleles[3], out double res1);
                            string f3 = ComputeOut.P_GT(alleles[1], alleles[2], out double res3);


                            row.ReversFormula = $"2 * {f2} * {f3}";
                            row.ReversResult = 2 * res1 * res3;

                            row.Freq = ComputeOut.Freq(alleles, lc.OutFormat.Rtf);
                        }
                    }
                    break;
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
            {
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
            else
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
            };
        }

        public override void Report(ComputeTable ct)
        {
            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[3]?.Profile?.Name)
                    );

                return;
            }

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.LR)
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_ccca_lr)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_4, this.Profiles[3]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
                return;
            }
            else
                base.Report(ct);

        }

    }
}
