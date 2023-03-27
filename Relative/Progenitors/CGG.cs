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
    /// Проверяемое лицо, предполагаемые бабушка и дедушка (LR) CGG — [1] стр.103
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
            Type = RC.TypeOfCompute.r_checked_person_allaged_grandf_grandm;
            Ord = RC.Ord.CG_ORD;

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
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));


                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    RC.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies));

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
            GC cc = new GC(row.First, row.Second);

            // Если генотип проверяемого лица гомозиготен
            if (RC.IsGM(row.Zero))
            {
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res1);
                row.ReversResult = res1;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                // Если один из прародителей имеет генотип совпадающий с проверяемым лицом
                // aa | aa | any
                if (cc.HaveGM_A(row.Zero[0]))
                {
                    //pa(2 – pa)
                    row.DirectFormula = ComputeOut.P_GA(row.Zero[0], out double res);
                    row.DirectResult = res;
                    return;
                };

                // Если генотипы прародителей имеют общие алели с проверяемым лицом
                // aa | ab | an, где n ≠ a
                if (cc.HaveAll_A(row.Zero[0]))
                {
                    // 0,75pa(2 – pa)
                    row.DirectFormula = $"0,75 * {ComputeOut.P_GA(row.Zero[0], out double res)}";
                    row.DirectResult = 0.75 * res;
                    return;
                };

                // Если генотипы прародителей имеют только один пересекающийся по а аллель
                // aa | ab | Любой, кроме an
                if (cc.All.Where(n=>n.Id == row.Zero[0].Id).Count() == 1)
                {
                    // 0,5pa(2 – pa)
                    row.DirectFormula = $"0,5 * {ComputeOut.P_GA(row.Zero[0], out double res)}";
                    row.DirectResult = 0.5 * res;
                    return;
                }

                // Если генотипы прародителей не имеют общих пересечений с генотипом проверяемого лица
                if (!cc.HaveAll_A(row.Zero[0]))
                {
                    RC.DirectZero(row);
                    return;
                }
            }
            else // Генотип проверяемого лица гетерозиготен
            {
                GC zf = new GC(row.Zero, row.First);
                GC fs = new GC(row.First, row.Second);

                {
                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                    string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                    string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                    row.ReversFormula = $"2 * {f1} * {f2} - {f3} * {f3}";
                    row.ReversResult = 2 * res1 * res2 - res3 * res3;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                }

                // Если один из прародителей имеет гомозиготный локус совпадающий с одним из аллелей проверяемого лица
                // ab | aa
                if (fs.HaveGM_AorB(new List<Allele> { row.Zero[0], row.Zero[1] }))
                {
                    Allele a = fs.GmGt.Item1[0];
                    Allele b = row.Zero.FirstOrDefault(n=>n.Id != a.Id);

                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string rf1 = ComputeOut.P_GA(a, out double rres1);
                    string rf2 = ComputeOut.P_GA(b, out double rres2);
                    string rf3 = ComputeOut.P_GT(a, b, out double rres3);
                    row.ReversFormula = $"2 * {rf1} * {rf2} - {rf3} * {rf3}";
                    row.ReversResult = 2 * rres1 * rres2 - rres3 * rres3;
                    row.Freq = ComputeOut.Freq(new List<Allele> { a, b }, lc.OutFormat.Rtf);


                    // Если прародители не содержат аллель b
                    // ab | aa | an или cn, где n ≠ b
                    if (!fs.HaveAny_A(b))
                    {
                        // pb(2 – pb)
                        row.DirectFormula = ComputeOut.P_GA(b, out double res1);
                        row.DirectResult = res1;
                        return;
                    }

                    // Если оба прародителя гомозиготны и содержат разные аллели генотипа проверяемого лица
                    // ab | aa | bb
                    if (fs.HaveGM_A(row.Zero[0]) && fs.HaveGM_A(row.Zero[1]))
                    {
                        // (pa + pb) × (2 – (pa + pb))
                        row.DirectFormula = ComputeOut.P_AB(a, b, out double res1);
                        row.DirectResult = res1;
                        return;
                    }

                    // Если хотя бы один прародитель содержит аллель b
                    // ab | aa | bn, где n ≠ b
                    if (fs.HaveAny_A(b))
                    {
                        //Allele aa = row.Zero.FirstOrDefault(n=>n.Id != b.Id);
                        // pb(2 – pb) + 0,5 × (pa(2 – pa) – 2pa pb)
                        string f1 = ComputeOut.P_GA(b, out double res1);
                        string f2 = ComputeOut.P_GA(a, out double res2);
                        string f3 = ComputeOut.P_GT(a, b, out double res3);
                        row.DirectFormula = $"{f1} + 0,5 * {f2} - {f3}";
                        row.DirectResult = res1 + 0.5 * res2 - res3;
                        return;
                    }

                    return;
                };

                // Если среди прародителей есть такой, что его генотип совпадает с генотипом проверяемого лица
                // ab | ab
                if (fs.HaveGT_AB(row.Zero))
                {
                    // Если генотипы прародителей совпадают
                    // ab | ab | ab
                    if (fs.CompareResult == CCR.GT_EQUAL)
                    {
                        // 0,75 × pa(2 – pa) + 0,75 × pb(2 – pb) – pa pb 
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                        row.DirectFormula = $"0,75 * {f1} + 0,75 * {f2} - {f3}";
                        row.DirectResult = 0.75 * res1 + 0.75 * res2 - res3;
                        return;
                    }

                    // Если генотипы прародителей пересекаются
                    // ab | ab | ac
                    if (fs.IsIntersect)
                    {
                        // 0,75 × pb(2 – pb) + 0,5 × (pa(2 – pa) – 2pa pb)
                        string f1 = ComputeOut.P_GA(row.Zero[1], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[0], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                        row.DirectFormula = $"0,75 * {f1} + 0,5 * ({f2} - {f3})";
                        row.DirectResult = 0.75 * res1 + 0.5 * (res2 - res3);
                        return;
                    }

                    // Если генотипы прародителей не пересекаются
                    // ab | ab | Любой, кроме an или bn
                    if (!fs.IsIntersect)
                    {
                        // 0,5 × pa(2 – pa) + 0,5 × pb(2 – pb)
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        row.DirectFormula = $"0,5 * {f1} + 0,5 * {f2}";
                        row.DirectResult = 0.5 * res1 + 0.5 * res2;
                        return;
                    }

                    return;
                }

                // Если локус одного из прародителей пересекается с локусами проверяемого лица
                // ab | ac
                if (fs.HaveAny_AorB(row.Zero))
                {
                    // Если локусы прародителей совпадают 
                    // ab | ac | ac
                    if (fs.CompareResult == CCR.GT_EQUAL)
                    {
                        // 0,75pb(2 – pb)
                        Allele b = RC.MinusLocuses(row.Zero, row.First)[0];
                        row.DirectFormula = $"0,75 * {ComputeOut.P_GA(b, out double res1)}";
                        row.DirectResult = 0.75 * res1;
                        return;
                    }

                    // Если локусы прародителей содержат аллели проверяемого лица
                    // ab | ac | bc
                    if (fs.HaveAll_AorB(row.Zero))
                    {
                        // 0,5 × pa(2 – pa) + 0,5 × (pb(2 – pb) – pa pb)
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                        string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                        row.DirectFormula = $"0,5 * {f1} + 0,5 * ({f2} - {f3})";
                        row.DirectResult = 0.5 * res1 + 0.5 * (res2 - res3);
                        return;
                    }

                    // Если локус одного из прародителей не содержит аллелей проверяемого лица
                    // ab | ac | Любой, кроме an или bn
                    if (!fs.HaveAll_AorB(row.Zero))
                    {
                        // 0,5pb(2 – pb)
                        Allele b = RC.MinusLocuses(row.Zero, fs.All)[0];
                        string f1 = ComputeOut.P_GA(b, out double res1);
                        row.DirectFormula = $"0,5 * {f1}";
                        row.DirectResult = 0.5 * res1;
                        return;
                    }

                    return;
                }

                // Если аллели ребенка не присутствуют в аллелях прародителей
                if (!fs.HaveGM_AorB(row.Zero))
                {
                    RC.DirectZero(row);
                    return;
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
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
            return;
        }

        #region Helper

        public static void CGG_R(ComputeRow row)
        {
            // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
            string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
            string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
            string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);

            row.ReversFormula = $"2 * {f1} * {f2} - {f3} * {f3}";
            row.ReversResult = 2 * res1 * res2 - res3 * res3;

            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);

        }

        #endregion
    }
}
