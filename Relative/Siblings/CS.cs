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
    /// Проверяемое лицо и один предполагаемый брат (сестра)  (LR) — [1] стр.86
    /// </summary>
    public class CS : IComputeMethod
    {
        public CS()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_verified_name;
            Fields[ComputeFields.First].Caption = PluggersRes.r_brother_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_allaged_sibling;
            Type = RC.TypeOfCompute.r_checked_person_allaged_sibling;
            Ord =  RC.Ord.CS_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
                new ComputeProfile{ Caption = PluggersRes.r_brother_name}
            };
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(2).Select(n => new Profile(n.Profile)).ToList();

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
                    l1?.SetValue(LIteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                     RC.SetIsMatchedRelative(item.Allelies, l1.Allelies);

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Брат: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    CS_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CS_LR(ComputeRow row)
        {
            GC cc = new GC(row.Zero, row.First);
            if (RC.IsGM(row.Zero))
            {
                switch (cc.CompareResult)
                {
                    case CCR.GM_EQUAL:
                        row.DirectFormula = "1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                        
                        _ReverceGM(row);
                        break;
                    case CCR.GM_NOT_EQUAL:
                        {
                            //(2pa pb × 2pa pb) / (pb(2 – pb))^2
                            string f1 = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res1);
                            string f2 = ComputeOut.P_GA2(row.First[0], out double res2);
                            row.DirectFormula = $"({f1} * {f1}) / {f2}";
                            row.DirectResult = (res1 * res1) / res2;
                            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.First[0] }, lc.OutFormat.Rtf);

                            _ReverceGM(row);
                        }
                        break;
                    case CCR.GM_GT_INTERSECT:
                        {
                            // (2pa(2 – pa) × 2pa pb – 2pa pb × 2pa pb) / (2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb)
                            string f1 = ComputeOut.P_GA(cc.GmGt.Item1[0], out double res1);                                         // pa(2 – pa)
                            string f2 = ComputeOut.P_GT(cc.GmGt.Item2[0], cc.GmGt.Item2[1], out double res2);                       // 2pa pb
                            string f3 = ComputeOut.P_GA(cc.Diff[0], out double res3);                                               // pb(2 – pb)
                            row.DirectFormula = $"(2 * {f1} * {f2} - {f2} * {f2}) / (2 * {f1} * {f3} - {f2} * {f2})";
                            row.DirectResult = (2 * res1 * res2 - res2 * res2) / (2 * res1 * res3 - res2 * res2);
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);

                            _ReverceGM(row);
                        }
                        break;
                    case CCR.GM_GT_NOT_INTERSECT:
                        {
                            // (2 × 2pa pb × 2pa pc) / (2pb(2 – pb) × pc(2 – pc) – 2pb pc × 2pb pc)
                            string f1 = ComputeOut.P_GA(cc.GmGt.Item2[0], out double res1); // pb(2 – pb)
                            string f2 = ComputeOut.P_GA(cc.GmGt.Item2[1], out double res2); // pc(2 – pc) 
                            string f3 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[0], out double res3); //2pa pb
                            string f4 = ComputeOut.P_GT(cc.GmGt.Item1[0], cc.GmGt.Item2[1], out double res4); //2pa pc
                            string f5 = ComputeOut.P_GT(cc.GmGt.Item2[0], cc.GmGt.Item2[1], out double res5); //2pb pc
                            row.DirectFormula = $"(2 * {f3} * {f4}) / (2 * {f1} * {f2} - {f5} * {f5})";
                            row.DirectResult = (2 * res3 * res4) / (2 * res1 * res2 - res5 * res5);
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item1[0], cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);

                            _ReverceGM(row);
                        }
                        break;
                    default:
                        break;
                }
            }
            else // Проверяемое лицо гетерозиготно
            {
                switch (cc.CompareResult)
                {
                    case CCR.GM_GT_INTERSECT:
                        {
                            // (2pa(2 – pa) × 2pa pb – 2pa pb × 2pa pb) /  (pa(2 – pa))^2
                            string f1 = ComputeOut.P_GA(cc.GmGt.Item2[0], out double res1); // pa(2 – pa)
                            string f2 = ComputeOut.P_GT(cc.GmGt.Item2[0], cc.GmGt.Item2[1], out double res2); //2pa pb
                            string f3 = ComputeOut.P_GA2(cc.GmGt.Item2[0], out double res3); // (pa(2 – pa))^2

                            row.DirectFormula = $"(2 * {f1} * {f2} - {f2} * {f2}) / {f3}";
                            row.DirectResult = (2 * res1 * res2 - res2 * res2) / res3;
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);

                            _ReverceGT(row);
                        }
                        break;
                    case CCR.GT_EQUAL:
                        {
                            // 1
                            row.DirectFormula = "1";
                            row.DirectResult = 1;
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item2[0], cc.GmGt.Item2[1] }, lc.OutFormat.Rtf);

                            _ReverceGT(row);
                        }
                        break;
                    case CCR.GT_INTERSECT:
                        {
                            // (2pa(2 – pa) × 2pb pc + 2 × 2pa pb × 2pa pc) / (2pa(2 – pa) × pc(2 – pc) – 2pa pc × 2pa pc)
                            string f1 = ComputeOut.P_GA(cc.Common[0], out double res1); // pa(2 – pa)
                            string f2 = ComputeOut.P_GA(cc.Diff[1], out double res2); // pc(2 – pc) 
                            string f3 = ComputeOut.P_GT(cc.First[0], cc.First[1], out double res3); //2pa pb
                            string f4 = ComputeOut.P_GT(cc.Second[0], cc.Second[1], out double res4); //2pa pc
                            string f5 = ComputeOut.P_GT(cc.First[1], cc.Second[1], out double res5); //2pb pc
                            row.DirectFormula = $"(2 * {f1} * {f5} + 2 * {f3} * {f4}) / (2 * {f1} * {f2} - {f4} * {f4})";
                            row.DirectResult = (2 * res1 * res5 + 2 * res3 * res4) / (2 * res1 * res2 - res4 * res4);
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.Common[0], cc.Diff[0], cc.Diff[1] }, lc.OutFormat.Rtf);

                            _ReverceGT(row);
                        }
                        break;
                    case CCR.GM_GT_NOT_INTERSECT:
                        {
                            // (2 × 2pa pc × 2pb pc) / (pc(2 – pc))^2
                            string f1 = ComputeOut.P_GA2(cc.GmGt.Item1[0], out double res1);
                            string f2 = ComputeOut.P_GT(cc.GmGt.Item2[0], cc.GmGt.Item1[0], out double res2); // 2 pa pc
                            string f3 = ComputeOut.P_GT(cc.GmGt.Item2[1], cc.GmGt.Item1[0], out double res3); // 2 pb pc

                            row.DirectFormula = $"(2 * {f2} * {f3}) / {f1}";
                            row.DirectResult = (2 * res2 * res3) / res1;
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.GmGt.Item2[0], cc.GmGt.Item2[1], cc.GmGt.Item1[0] }, lc.OutFormat.Rtf);

                            _ReverceGT(row);
                        }
                        break;
                    case CCR.GT_NOT_INTERSECT:
                        {
                            // (2 × 2pa pc × 2pb pd + 2 × 2pa pd × 2pb pc) / (2pc(2 – pc) × pd(2 – pd) – 2pc pd × 2pc pd)

                            string f1 = ComputeOut.P_GA(cc.Second[0], out double res1); // pc(2 – pc)
                            string f2 = ComputeOut.P_GA(cc.Second[1], out double res2); // pd(2 – pd) 
                            string f3 = ComputeOut.P_GT(cc.First[0], cc.Second[0], out double res3); //2pa pc
                            string f4 = ComputeOut.P_GT(cc.First[1], cc.Second[1], out double res4); //2pb pd
                            string f5 = ComputeOut.P_GT(cc.First[0], cc.Second[1], out double res5); //2pa pd
                            string f6 = ComputeOut.P_GT(cc.First[1], cc.Second[0], out double res6); //2pb pc
                            string f7 = ComputeOut.P_GT(cc.Second[0], cc.Second[1], out double res7); //2pc pd
                            row.DirectFormula = $"(2 * {f3} * {f4} + 2 * {f5} * {f6}) / (2 * {f1} * {f2} - {f7} * {f7})";
                            row.DirectResult = (2 * res3 * res4 + 2 * res5 * res6) / (2 * res1 * res2 - res7 * res7);
                            row.Freq = ComputeOut.Freq(new List<Allele> { cc.First[0], cc.First[1], cc.Second[0], cc.Second[1] }, lc.OutFormat.Rtf);

                            _ReverceGT(row);
                        }
                        break;
                    default:
                        break;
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
