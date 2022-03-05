using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using lc = LiteGL.Compute;
using System.Text;
using System.Threading.Tasks;
using LiteGL.Reports;
using LiteGL.Data;

namespace Relative
{
    /// <summary>
    /// Трое детей и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class CCCA : IComputeMethod
    {
        public CCCA()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);
            ComputeCommon.SetOptions(this, ComputeOptionType.LR);

            Caption = PluggersRes.r_child_child_child_alleged;
            Type = RelativeCommon.TypeOfCompute.r_child_child_child_alleged;
            Ord = RelativeCommon.Ord.CCCA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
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
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this) ).Count() != 0)
                    return;

                // Проверка вомзожности появления текущего набора локусов у детей по локусам их родителей
                if ((ct.Reason = RelativeCommon.CheckParentChildLocuses(profiles, this) ).Count() != 0)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы детей и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + item.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + l1.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 3: " + l2.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + l3.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Генотип предполагаемого родителя должен содрежать аллели каждого из детей
                    if (!Locus.IncludeAnyAllelies(item.Allelies, l3.Allelies) ||
                        !Locus.IncludeAnyAllelies(l1.Allelies, l3.Allelies) ||
                        !Locus.IncludeAnyAllelies(l2.Allelies, l3.Allelies))
                    {
                        ct.Reason = new List<string> { PluggersRes.r_list_allele_error_1 };
                        return;
                    }

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { l3.Allelies, item.Allelies, l1.Allelies, l2.Allelies });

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
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l3.Allelies.AlleleOrder()
                        };
                        CA.CA_R(row);
                        
                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                        row.Third = l3.Allelies.AlleleOrder();
                    }
                    // Если аллели двух из трех детей в локусе совпадают, то расчет ведется как и для случая 
                    // два ребенка и один предполагаемый родитель
                    else
                    {
                        Tuple<List<Locus>, List<Locus>> v = Locus.GetEqualDiffAllele(item, l1, l2);

                        if (v.Item1.Count == 2) // Два ребенка совпадают
                        {
                            row = new ComputeRow
                            {
                                Locus = item,
                                Zero = v.Item1[0].Allelies.AlleleOrder(),
                                First = v.Item2[0].Allelies.AlleleOrder(),
                                Second = l3.Allelies.AlleleOrder()
                            };
                            CCA.CCA_R(row);

                            row.Zero = item.Allelies.AlleleOrder();
                            row.First = l1.Allelies.AlleleOrder();
                            row.Second = l2.Allelies.AlleleOrder();
                            row.Third = l3.Allelies.AlleleOrder();
                        }
                        else
                            CCCA_R(row);
                    }

                    Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
                    Debug.WriteLine($"Freuqency: {row.Freq}");
                    Debug.WriteLine("");

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message};
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);
            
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
            new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_ccca_lr)?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                .Replace(ReportToWord.D_P2, this.Profiles[2]?.Profile?.Name)
                .Replace(ReportToWord.D_P3, this.Profiles[3]?.Profile?.Name)
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
        }


        /// <summary>
        /// Расчет для трех детей и одного предполагаемого родителя
        /// </summary>
        /// <param name="row"></param>
        /// <exception cref="NotImplementedException"></exception>
        public static void CCCA_R(ComputeRow row)
        {
            // Если есть гомозиготные дети
            List<IEnumerable<Allele>> locuses = new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second };
            List<IEnumerable<Allele>> gm = locuses.Where(n => n.Count() == 1).ToList();
            switch (gm.Count())
            {
                case 1:
                    {
                        Allele a = gm.ElementAt(0).ElementAt(0); // Гомозиготный аллель
                        Allele b = Locus.MinusAllelies(new List<IList<Allele>> { row.Zero, row.First, row.Second}, new List<IList<Allele>> { row.Third}).FirstOrDefault();

                        row.DirectFormula = ComputeOut.P_GT(a, b, out double res);
                        row.DirectResult = res;

                        Allele c = Locus.AllAllelies(locuses).Except(new List<Allele>() { a, b }, new AlleleIdNameComparer()).FirstOrDefault();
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
                        Tuple<List<IEnumerable<Allele>>, List<IEnumerable<Allele>>> eq = Locus.GetEqualDiffLocusEx(row.Third, new List<IList<Allele>> { row.Zero, row.First, row.Second });
                        List<Allele> all = Locus.AllAllelies(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second, row.Third });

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
                            List<Allele> alleles = Locus.AllAllelies(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second, row.Third });
                            
                            List<Allele> da = Locus.MinusAllelies(new List<IList<Allele>> { row.Zero, row.First, row.Second},
                                new List<IList<Allele>> { row.Third});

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

    }
}
