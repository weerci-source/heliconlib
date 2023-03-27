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
    /// Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра) (LR) CAS — [1] стр.94
    /// </summary>
    public class CAS : IComputeMethod
    {
        public CAS()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_verified_name;
            Fields[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_alleged_sibling_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_alleged_parent_alleged_sibling;
            Type = RC.TypeOfCompute.r_checked_person_alleged_parent_alleged_sibling;
            Ord = RC.Ord.CAS_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_sibling_name}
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

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx())
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы предполагаемого родителя 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    // Получаем локусы сиблинга
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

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
                    Debug.WriteLine("Проверяемое лицо: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Предполагаемый родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Брат (Сестра): " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    CAS_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CAS_LR(ComputeRow row)
        {
            GC zf = new GC(row.Zero, row.First);
            GC fs = new GC(row.First, row.Second);
            GC zs = new GC(row.Zero, row.Second);
            
            // Если генотипы проверяемого лица и предполагаемого родителя не пересекается - мутация
            if (!zf.IsIntersect)
            {
                RC.DirectZero(row);
                return;
            }

            // Если генотип проверяемого лица гомозиготен
            if (RC.IsGM(row.Zero))
            {
                // Revers formula  (pa(2 – pa))^2
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double res);
                row.ReversResult = res;

                // Если генотипы проверяемого лица и родителя совпадают 
                // aa | aa 
                if (RC.IsEqualAllele(new List<List<Allele>> { row.Zero, row.First }))
                {
                    // Если генотипы родителя и сиблинга совпадают
                    // aa | aa | aa
                    if (fs.CompareResult == CCR.GM_EQUAL)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                        return;
                    }

                    // Если генотипы родителя и сиблинга пересекаются
                    // aa | aa | ab
                    if (fs.IsIntersect)
                    {
                        //2pa pb / (pb(2 – pb))
                        string f1 = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res1);
                        string f2 = ComputeOut.P_GA(fs.Diff[0], out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Second[0], row.Second[1], }, lc.OutFormat.Rtf);
                        return;
                    }

                    RC.DirectZero(row);
                    return;
                }

                // Если генотипы проверяемого и родителя пересекаются
                // aa | ab
                if (fs.IsIntersect)
                {
                    // aa | ab | aa
                    if (fs.HaveGM_A(row.Zero[0]))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // aa | ab | ab
                    if (fs.CompareResult == CCR.GT_EQUAL)
                    {
                        // pa(2 – pa) / (pa + pb)(2 – (pa + pb))
                        string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                        string f2 = ComputeOut.P_AB(row.Zero[0], zf.Diff[0], out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], zf.Diff[0] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // aa | ab | ac or bc
                    if (fs.IsIntersect)
                    {
                        Allele c = RC.MinusLocuses(row.Second, row.First)[0];
                        // 2pa pc / (pc(2 – pc))
                        string f1 = ComputeOut.P_GT(row.Zero[0], c, out double res1);
                        string f2 = ComputeOut.P_GA(c, out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], c }, lc.OutFormat.Rtf);
                        return;
                    }

                    RC.DirectZero(row);
                    return;
                }

                RC.DirectZero(row);
                return;
            }

            // Если генотип проверяемого лица гетерозиготен
            else
            {

                {
                    // Revers formula  2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                    string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);
                    string f2 = ComputeOut.P_GA(row.Zero[1], out double res2);
                    string f3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res3);
                    row.ReversFormula = $"2 * {f1} * {f2} - {f3} * {f3}";
                    row.ReversResult = 2 * res1 * res2 - res3 * res3;
                }

                // Если родитель гомозиготен
                // ab | aa
                if (RC.IsGM(row.First))
                {
                    // ab | aa | aa
                    if (RC.IsGM(row.Second) && fs.IsIntersect)
                    {
                        // 2pa pb / (pa(2 – pa))
                        string f1 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res1);
                        string f2 = ComputeOut.P_GA(row.First[0], out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | aa | ab
                    if (zs.CompareResult == CCR.GT_EQUAL)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | aa | ac
                    if(fs.IsIntersect)
                    {
                        // 2pb pc / (pc(2 – pc))
                        string f1 = ComputeOut.P_GT(zf.Diff[0], fs.Diff[0], out double res1);
                        string f2 = ComputeOut.P_GA(fs.Diff[0], out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], zf.Diff[0], fs.Diff[0], }, lc.OutFormat.Rtf);
                        return;
                    }

                    RC.DirectZero(row);
                    return;
                }

                // Если проверяемое лицо и родитель совпадают
                // ab | ab
                if (zf.CompareResult == CCR.GT_EQUAL)
                {
                    // ab | ab | aa
                    if (fs.IsIntersect && RC.IsGM(row.Second))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ab | ab
                    if (fs.CompareResult == CCR.GT_EQUAL)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ab | ac
                    if (fs.IsIntersect)
                    {
                        Allele c = RC.MinusLocuses(row.Second, row.First)[0];
                        
                        // (2pa pc + 2pb pc) / (pc(2 – pc))
                        string f1 = ComputeOut.P_GT(row.Zero[0], c, out double res1);
                        string f2 = ComputeOut.P_GT(row.Zero[1], c, out double res2);
                        string f3 = ComputeOut.P_GA(c, out double res3);
                        row.DirectFormula = $"({f1} + {f2}) / {f3}";
                        row.DirectResult = (res1 + res2) / res3;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1], c }, lc.OutFormat.Rtf);
                        return;
                    }

                    RC.DirectZero(row);
                    return;
                }

                // Если проверяемое лицо и родитель пересекаются
                // ab | ac
                if (zf.IsIntersect)
                {
                    Allele c = RC.MinusLocuses(row.First, row.Zero)[0];
                    Allele a = zf.Common[0];
                    Allele b = RC.MinusLocuses(row.Zero, row.First)[0];
                    
                    // ab | ac | aa
                    if (RC.IsGM_A(row.Second, a))
                    {
                        //2pa pb / (pa(2 – pa))
                        string f1 = ComputeOut.P_GT(a, b, out double res1);
                        string f2 = ComputeOut.P_GA(a, out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1  / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { a, b }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ac | ab
                    if (zs.CompareResult == CCR.GT_EQUAL)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ac | ac
                    if (fs.CompareResult == CCR.GT_EQUAL)
                    {
                        // (2pa pb +2pb pc) / ((pa + pc)(2 – (pa + pc)))
                        string f1 = ComputeOut.P_GT(a, b, out double res1);
                        string f2 = ComputeOut.P_GT(b, c, out double res2);
                        string f3 = ComputeOut.P_AB(a, c, out double res3);
                        row.DirectFormula = $"({f1} + {f2}) / {f3}";
                        row.DirectResult = (res1 + res2)  / res3;
                        row.Freq = ComputeOut.Freq(new List<Allele> { a, b, c }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ac | ad
                    if (zs.IsIntersect && RC.HaveAll_A(new List<List<Allele>> { row.Zero, row.First, row.Second}, a))
                    {
                        Allele d = RC.MinusLocuses(row.Second, row.First)[0];
                        // 2pb pd / (pd(2 – pd))
                        string f1 = ComputeOut.P_GT(b, d, out double res1);
                        string f2 = ComputeOut.P_GA(d, out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { a, b, d }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ac | cc
                    if (RC.IsGM(row.Second) && fs.HaveGM_A(fs.Common[0]))
                    {
                        // 2pb pc / (pc(2 – pc))
                        string f1 = ComputeOut.P_GT(b, c, out double res1);
                        string f2 = ComputeOut.P_GA(c, out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { b, c }, lc.OutFormat.Rtf);
                        return;
                    }
                    // Если сиблинг равен разнице между проверяемым и родителем
                    // ab | ac | bc
                    if (RC.IsEqualAllele(new List<List<Allele>> { row.Second, zf.Diff }))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
                        return;
                    }
                    // ab | ac | cd
                    if (!zs.IsIntersect)
                    {
                        Allele d = RC.MinusLocuses(row.Second, row.First)[0];
                        // 2pb pd / (pd(2 – pd))
                        string f1 = ComputeOut.P_GT(b, d, out double res1);
                        string f2 = ComputeOut.P_GA(d, out double res2);
                        row.DirectFormula = $"{f1} / {f2}";
                        row.DirectResult = res1 / res2;
                        row.Freq = ComputeOut.Freq(new List<Allele> { b, d }, lc.OutFormat.Rtf);
                        return;
                    }

                    RC.DirectZero(row);
                    return;
                }

                RC.DirectZero(row);
                return;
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
    }
}
