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

namespace Relative.Siblings
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Проверяемое лицо и два предполагаемых брата (сестры) (LR) — [1] стр.90
    /// </summary>
    public class CSS : IComputeMethod
    {
        public CSS()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_verified_name;
            Fields[ComputeFields.First].Caption = PluggersRes.r_brother_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_brother_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_alaged_sibling_allaged_sibling;
            Type = RC.TypeOfCompute.r_checked_person_alaged_sibling_allaged_sibling;
            Ord = RC.Ord.CSS_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
                new ComputeProfile{ Caption = PluggersRes.r_brother_name},
                new ComputeProfile{ Caption = PluggersRes.r_brother_name}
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

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по первому брату*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы сиблинга 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null)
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
                    Debug.WriteLine("Брат: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Сестра: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    /*
                     Если в результате анализа генетических признаков предполагаемых братьев (сестер) устанавливают, что в исследуемом локусе 
                    генотипы совпадают, то определение вероятностей проводят так же, как и для случая, когда устанавливается родство между 
                    проверяемым лицом и одним предполагаемым братом (сестрой).
                    */
                    if (RC.IsEqualAllele(new List<List<Allele>> { row.First, row.Second }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l1.Allelies.AlleleOrder()
                        };

                        CS.CS_LR(row);

                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                    }

                    CSS_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CSS_LR(ComputeRow row)
        {
            GC ccFS = new GC(row.First, row.Second);
            if (RC.IsGM(row.Zero))
            {
                // Для всех кроме пр.г = 0 обратная гипотеза (pa(2 – pa))^2
                _ReverceGM(row);

                // Если пара содержит гомозиготный локус равный локусу предполагаемого лица:
                if (ccFS.HaveGM_A(row.Zero[0]))
                {
                    row.DirectFormula = $"1";
                    row.DirectResult = 1;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                    return;
                }

                // Если локусы сиблингов гетерозиготны и не пересекаются  ab | cd
                if (ccFS.CompareResult == CCR.GT_NOT_INTERSECT || ccFS.CompareResult == CCR.GM_GT_NOT_INTERSECT)
                {
                    _ResultZero(row);
                    row.IsMutant = true;
                    return;
                }

                // Если пара содержит гомозиготный локус не пересекающийся с локусом предполагаемого лица:
                if (ccFS.HaveGM_Not_A(row.Zero[0]))
                // (2pa pb × 2pa pb) / (2pb (2 – pb) × 2pa pb)
                {
                    string f1 = ComputeOut.P_GT(row.Zero[0], ccFS.GmGt.Item1[0], out double res1);      // 2pa pb
                    string f2 = ComputeOut.P_GA(ccFS.GmGt.Item1[0], out double res2);                   // pb (2 - pb)

                    row.DirectFormula = $"({f1} * {f1}) / (2 * {f2} * {f1})";
                    row.DirectResult = (res1 * res1) / (2 * res2 * res1);
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], ccFS.GmGt.Item1[0] }, lc.OutFormat.Rtf);

                    return;
                }

                // Если локусы сиблингов пересекаются по локусу предполагаемого лица:
                if (ccFS.HaveAll_A(row.Zero[0]))
                // пр.г. (2 × 2pa pb × 2pa pc) / (2pa(2 – pa) × 2pb pc + 2 × 2pa pb × 2pa pc), где а - локус пред. лица
                {
                    string f1 = ComputeOut.P_GT(row.Zero[0], ccFS.Diff[0], out double res1);    // 2pa pb
                    string f2 = ComputeOut.P_GT(row.Zero[0], ccFS.Diff[1], out double res2);    // 2pa pc
                    string f3 = ComputeOut.P_GA(row.Zero[0], out double res3);                  // pa (2 - pa)
                    string f4 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Diff[1], out double res4);   // 2pb pc

                    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f4} + 2 * {f1} * {f2})";
                    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res4 + 2 * res1 * res2);
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], ccFS.Diff[0], ccFS.Diff[1] }, lc.OutFormat.Rtf);

                    return;
                };

                // Если локусы сиблингов пересекаются не по локусу предполагаемого лица:
                Allele b = ccFS.Common[0];
                if (!Allele.Equal(b, row.Zero[0]))
                // 2 × 2pa pb × 2pa pc) / (2pb(2 – pb) × 2pa pc + 2 × 2pa pb × 2pb pc)
                {
                    Allele c = ccFS.Minus_Allelies(new List<Allele> { row.Zero[0], b }).FirstOrDefault();
                    string f1 = ComputeOut.P_GT(row.Zero[0], b, out double res1);       // 2pa pb
                    string f2 = ComputeOut.P_GT(row.Zero[0], c, out double res2);       // 2pa pc
                    string f3 = ComputeOut.P_GA(b, out double res3);                    // pb (2 - pb)
                    string f4 = ComputeOut.P_GT(b, c, out double res4);                 // 2pb pc

                    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f2} + 2 * {f1} * {f4})";
                    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res2 + 2 * res1 * res4);
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], b, c }, lc.OutFormat.Rtf);

                    return;
                }
            }
            else // Проверяемое лицо гетерозиготно
            {
                // Для всех случаев, кроме мутаций обратная гипотеза равна - 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                _ReverceGT(row);

                // Если среди сиблингов имеется генотип совпадающий с предполагаемым лицом:
                // ab | ab | любой
                if (ccFS.HaveGT_AB(row.Zero))
                {
                    row.DirectFormula = "1";
                    row.DirectResult = 1;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);

                    return;
                }

                // Если у проверяемого лица нет пересечений с сиблингами
                // ab | Любой, кроме an или bn | Любой, кроме an или bn 
                if (RC.CommonAllelies(row.Zero, row.First).Count() == 0 && RC.CommonAllelies(row.Zero, row.Second).Count() == 0)
                {
                    _ResultZero(row);
                    row.IsMutant = true;
                    return;
                }

                // Если имеется гомозиготный сиблинг, пересекающийся с предполагаемым лицом и сиблинги пересекаются:
                // ab | aa | ac
                if(ccFS.HaveGM_AorB(row.Zero) && ccFS.CompareResult == CCR.GM_GT_INTERSECT)
                // (2pa pb × 2pa pc) / (2pa(2 – pa) × 2pa pc)
                {
                    string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res1);         // 2pa pb
                    string f2 = ComputeOut.P_GT(ccFS.Common[0], ccFS.Diff[0], out double res2);     // 2pa pc
                    string f3 = ComputeOut.P_GA(ccFS.Common[0], out double res3);                   // pa(2 - pa)

                    row.DirectFormula = $"({f1} * {f2}) / (2 * {f3} * {f2})";
                    row.DirectResult = (res1 * res2) / (2 * res3 * res2);
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], ccFS.Diff[0] }, lc.OutFormat.Rtf);

                    return;
                }

                // Если имеется гомозиготный сиблинг, пересекающийся с предполагаемым лицом, оба сиблинга имеют совпадающие локусы с
                // предполагаемым лицом, но сами не пересекаются:
                // ab | aa | bn
                if (ccFS.HaveGM_AorB(row.Zero) && ccFS.HaveAll_AorB(row.Zero) && ccFS.CompareResult == CCR.GM_GT_NOT_INTERSECT)
                {
                    row.DirectFormula = $"1";
                    row.DirectResult = 1;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);

                    return;
                }

                // Если имеется гомозиготный сиблинг, пересекающийся с предполагаемым лицом, сиблинги не пересекаются и гетерозиготный локус не
                // пересекается с предполагаемым лицом:
                // ab | aa | cd
                if( ccFS.HaveGM_AorB(row.Zero) 
                    && ccFS.CompareResult == CCR.GM_GT_NOT_INTERSECT 
                    && RC.IncludeAnyAllelies(row.Zero, ccFS.GmGt.Item2))
                {
                    _ResultZero(row);
                    row.IsMutant = true;
                    return;
                }

                // Если в сиблингах имеется гомозиготный локус, который не пересекается с предполагаемым лицом, но пересекается с сиблингом
                // ab | ac | cc
                if (ccFS.HaveGM_Not_AorB(row.Zero) && ccFS.IsIntersect)
                // (2 × 2pa pc × 2pb pc) / (2pc(2 – pc) × 2pa pc)
                {
                    Allele c = ccFS.GmGt.Item1[0];
                    string f1 = ComputeOut.P_GT(row.Zero[0], c, out double res1);  // 2pa pc
                    string f2 = ComputeOut.P_GT(row.Zero[1], c, out double res2);  // 2pb pc
                    string f3 = ComputeOut.P_GA(c, out double res3);               // pc (2 - pc)

                    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f1})";
                    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res1);
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], c }, lc.OutFormat.Rtf);

                    return;
                }

                // Если сиблинги гомозиготны оба и один из них не пересекается с предполагаемым лицом и между собой они не пересекаются
                // ab | aa | cc
                if (ccFS.HaveGM_Not_AorB(row.Zero) && !ccFS.IsIntersect )
                {
                    _ResultZero(row);
                    row.IsMutant = true;
                    return;
                }

                // Если пересечение сиблингов - гетерозиготное
                if (ccFS.IsGT)
                {
                    // Если оба сиблинга пересекаются с предполагаемым лицом и между собой
                    // ab | ac | bc 
                    if (ccFS.HaveAll_AorB(row.Zero) && ccFS.IsIntersect )
                    // (2 × 2pa pb × 2pa pc + 2 × 2pa pb × 2pb pc +2 × 2pa pc × 2pb pc) / (2pc(2 – pc) × 2pa pb + 2 × 2pa pc × 2pb pc)
                    {
                        Allele c = ccFS.Common[0];
                        string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res1);     // 2pa pb
                        string f2 = ComputeOut.P_GT(row.Zero[0], c, out double res2);               // 2pa pc
                        string f3 = ComputeOut.P_GT(row.Zero[1], c, out double res3);               // 2pb pc
                        string f4 = ComputeOut.P_GA(c, out double res4);                            // pc (2 - pc)

                        row.DirectFormula = $"(2 * {f1} * {f2} + 2 * {f1} * {f3} + 2 * {f2} * {f3}) / (2 * {f4} * {f1} + 2 * {f2} * {f3})";
                        row.DirectResult = (2 * res1 * res2 + 2 * res1 * res2 + 2 * res2 * res3) / (2 * res4 * res1 + 2 * res2 * res3);
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], c }, lc.OutFormat.Rtf);

                        return;
                    }

                    // Если оба сиблинга пересекаются с предполагаемым лицом, но не пересекаются между собой
                    // ab | ac | bd
                    if (ccFS.HaveAll_AorB(row.Zero) && !ccFS.IsIntersect)
                    // (2 × 2pa pd × 2pb pc) / (2 × 2pa pb × 2pc pd + 2 × 2pa pd × 2pb pc)
                    {
                        List<Allele> als = RC.DiffAllelies(ccFS.All, row.Zero);
                        string f1 = ComputeOut.P_GT(row.First[0], row.Second[1], out double res1);  // 2pa pd
                        string f2 = ComputeOut.P_GT(row.Second[0], row.First[1], out double res2);  // 2pb pc
                        string f3 = ComputeOut.P_GT(row.First[0], row.Second[0], out double res3);  // 2pa pb
                        string f4 = ComputeOut.P_GT(row.First[1], row.Second[1], out double res4);  // 2pc pd

                        row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f4} + 2 * {f1} * {f2})";
                        row.DirectResult = (2 * res1 * res2) / (2 * res3 * res4 + 2 * res1 * res2);
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.First[0], row.First[1], row.Second[0], row.Second[1] }, lc.OutFormat.Rtf);

                        return;
                    }

                    // Если в сиблингах есть гетерозиготный локус не пересекающийся с предполагаемым лицом, но пересекающийся с сиблингом
                    // ab | ac | cd
                    List<Allele> res = ccFS.HaveGT_Not_AorB(row.Zero);
                    if (res.Count > 0 && ccFS.IsIntersect)
                    // (2 × 2pa pd × 2pb pc) / (2pc(2 – pc) × 2pa pd + 2 × 2pa pc × 2pc pd)
                    {
                        string f1 = ComputeOut.P_GT(row.Zero[0], res[1], out double res1);  // 2pa pd
                        string f2 = ComputeOut.P_GT(row.Zero[1], res[0], out double res2);  // 2pb pc
                        string f3 = ComputeOut.P_GA(res[0], out double res3);               // pc (2 - pc)
                        string f4 = ComputeOut.P_GT(row.Zero[0], res[0], out double res4);  // 2pa pc
                        string f5 = ComputeOut.P_GT(res[0], res[1], out double res5);       // 2pc pd

                        row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f1} + 2 * {f4} * {f5})";
                        row.DirectResult = (2 * res1 * res2) / (2 * res3 * res1 + 2 * res4 * res5);
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], res[0], res[1] }, lc.OutFormat.Rtf);

                        return;
                    }

                    _ResultZero(row);
                    row.IsMutant = true;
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

        #region Helper

        private static void _ResultZero(ComputeRow row)
        {
            row.DirectFormula = "-";
            row.DirectResult = 1;
            row.ReversFormula = "-";
            row.ReversResult = 1;
        }

        private static void _ReverceGM(ComputeRow row)
        {
            // (pa(2 – pa))2
            row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res);
            row.ReversResult = res;

        }

        private static void _ReverceGT(ComputeRow row)
        {
            // 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
            string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
            string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
            string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
            row.ReversFormula = $"2 * {f1} * {f2} - {f3} * {f3}";
            row.ReversResult = 2 * res1 * res2 - res3 * res3;
        }

        #endregion

    }
}
