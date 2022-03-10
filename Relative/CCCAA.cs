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

namespace Relative
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Трое детей и два предполагаемых родителя (P) — [1] стр. 44
    /// </summary>
    public class CCCAA : IComputeMethod
    {
        public CCCAA()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Fourth].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_child_child_alleged_alleged;
            Type = RelativeCommon.TypeOfCompute.r_child_child_child_alleged_alleged;
            Ord = RelativeCommon.Ord.CCCAA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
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
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(5).Select(n => new Profile(n.Profile)).ToList();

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

                    item.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(0));

                    // Получаем локусы детей и предполагаемых родителей
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    Locus l4 = profiles.ElementAt(4).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l4.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(4));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null || l4 == null)
                        continue;

                    // Генотип известного и предполагаемых родитей должны содрежать аллели каждого из детей
                    List<string> child = new List<string>();
                    if (!RelativeCommon.ConsistOfParent(new List<Locus> { l3, l4 }, new List<Locus> { item, l1, l2 }, child))
                    {
                        ct.Reason = new List<string> { string.Format(PluggersRes.error_locus_analitics_7, child.Aggregate((n, next) => $"{n} {next}")) };
                        return;
                    }

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies.Concat(l1.Allelies).Concat(l2.Allelies), l3.Allelies.Concat(l4.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                        Fourth = l4.Allelies.AlleleOrder()
                    };

                    /*
                     В случае, когда генотипы трех детей в исследуемом локусе совпадают, определение вероятности случайного совпадения генетических
                     признаков проводят так же, как и для случая, когда устанавливается родство между одним ребенком и парой предполагаемых родителей
                     или между двумя детьми и парой предполагаемых родителей.
                     */
                    Tuple<List<Locus>, List<Locus>> locuses = Locus.GetEqualDiffAllele(item, l1, l2);
                    if (locuses.Item1.Count == 3)
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l3.Allelies.AlleleOrder(),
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
                        row.Fourth = l4.Allelies.AlleleOrder();

                    }
                    else if (locuses.Item1.Count == 2)
                    {
                        Debug.WriteLine(item.Name);
                        Debug.WriteLine("Ребенок 1: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Ребенок 2: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 1: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 2: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("");

                        CCAA.CCAA_P(row);
                    }
                    else
                    {
                        Debug.WriteLine(item.Name);
                        Debug.WriteLine("Ребенок 1: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Ребенок 2: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Ребенок 3: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 1: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("Родитель 2: " + row.Fourth.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                        Debug.WriteLine("");

                        CCCAA_P(row);
                    }

                    ct.Add(row);

                }
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        private void CCCAA_P(ComputeRow row)
        {
            Tuple<List<IList<Allele>>, List<IList<Allele>>> l = Locus.HaveGM(new List<IList<Allele>> { row.Zero, row.First, row.Second });
            List<Allele> al = Locus.AllAllelies(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second });
            if (l.Item1.Count > 0) // Имеются в наличии гомозиготные локусы
            {
                if (l.Item1.Count == 2) // Имеется 2 гомозиготных локуса
                {
                    string f = ComputeOut.P_GT(l.Item1[0][0], l.Item1[1][0], out double res);
                    row.DirectFormula = $"{f} * {f}";
                    row.DirectResult = res * res;

                    row.Freq = ComputeOut.Freq(new List<Allele> { l.Item1[0][0], l.Item1[1][0] }, lc.OutFormat.Rtf);
                }
                else
                {
                    List<Allele> diff = Locus.DiffAllelies(al, l.Item1[0]);
                    //2 × 2pa pb × 2pa pc
                    string f1 = ComputeOut.P_GT(l.Item1[0][0], diff[0], out double res);
                    string f2 = ComputeOut.P_GT(l.Item1[0][0], diff[1], out double res1);
                    row.DirectFormula = $"2 * {f1} * {f2}";
                    row.DirectResult = 2 * res * res1;

                    row.Freq = ComputeOut.Freq(new List<Allele> { l.Item1[0][0], diff[0], diff[1] }, lc.OutFormat.Rtf);
                }
            }
            else // Только гетерозиготные локусы
            {
                if (al.Count == 3) // Общее количество различных аллелей равно 3
                {
                    string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res1);
                    string f2 = ComputeOut.P_GT(row.First[0], row.First[1], out double res2);
                    string f3 = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res3);
                    row.DirectFormula = $"2 * {f1} * {f3} + 2 * {f1} * {f2} + 2 * {f2} * {f3}";
                    row.DirectResult = 2 * res1 * res3 + 2 * res1 * res2 + 2 * res2 * res3;
                    
                    row.Freq = ComputeOut.Freq(al, lc.OutFormat.Rtf);
                }
                else
                {
                    string f1 = ComputeOut.P_GT(row.Third[0], row.Third[1], out double res1);
                    string f2 = ComputeOut.P_GT(row.Fourth[0], row.Fourth[1], out double res2);
                   
                    row.DirectFormula = $"2 * {f1} * {f2}";
                    row.DirectResult = 2 * res1 * res2;

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Third[0], row.Third[1], row.Fourth[0], row.Fourth[1]}, lc.OutFormat.Rtf);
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

    }
}
