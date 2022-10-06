using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using LiteGL.ViewModels;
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
    /// Ребенок, бабушка (дедушка) и проверяемый родитель ребенка (P) — [1] стр.48
    /// </summary>
    public class CGV : IComputeMethod
    {
        public CGV()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_verified_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_grand_verifed;
            Type = RC.TypeOfCompute.r_child_grand_verifed;
            Ord = RC.Ord.CGV_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name},
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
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

                    // Получаем локусы прародителя и родителя 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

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
                        Second = l2.Allelies.AlleleOrder()
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Проверяемый родитель: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    string res = CGV_P(row);
                    if (res != string.Empty)
                        ct.Reason.Add(res);

                    ct.Add(row);

                    if (ct.Reason.Count > 0)
                    {
                        List<string> reason = new List<string>(ct.Reason);
                        ct.Clear();
                        ct.Reason = reason;
                    }
                }

            }
            catch (Exception e)
            {
                List<string> reason = new List<string>(ct.Reason);
                ct.Clear();
                if (reason.Count == 0)
                    ct.Reason = new List<string> { e.Message };
                else
                    ct.Reason = reason;
            }
        }

        public static string CGV_P(ComputeRow row)
        {
            string result = string.Empty;
            GC zf = new GC(row.Zero, row.First);
            GC fs = new GC(row.First, row.Second);
            // Если локус ребенка гомозиготен
            if (RC.IsGM(row.Zero))
            {
                switch (zf.CompareResult)
                {
                    case CCR.GM_EQUAL:
                    case CCR.GM_GT_INTERSECT:
                        // aa | an | an -> pa(2 – pa)
                        {
                            // Если предполагаемый родитель не имеет аллели a - ошибка
                            if (!row.Second.Any(n => n.Id == row.Zero[0].Id))
                                return string.Format(PluggersRes.method_cgv_error_1, row.Locus.Name, row.Zero[0].Name);


                            row.DirectFormula = ComputeOut.P_GA(row.Zero[0], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                            break;
                        }
                    case CCR.GM_NOT_EQUAL:
                        // aa | bb | ab -> 2papb
                        {
                            // Предполагаемый родитель должен иметь локус ab
                            if (!RC.Have_AandB(row.Second, row.Zero[0], row.First[0]))
                                return string.Format(PluggersRes.method_cgv_error_2, row.Locus.Name, row.Zero[0].Name, row.First[0].Name);

                            row.DirectFormula = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.First[0] }, lc.OutFormat.Rtf);
                            break;
                        }
                    case CCR.GM_GT_NOT_INTERSECT:
                        // aa | bc | ab or ac -> 2pa pb + 2pa pc
                        {
                            // Предполагаемый родитель должен иметь локус ab или ac
                            if (!(RC.Have_AandB(row.Second, row.Zero[0], row.First[0]) || RC.Have_AandB(row.Second, row.Zero[0], row.First[1])))
                                return string.Format(PluggersRes.method_cgv_error_5, row.Locus.Name,
                                    $"{row.Zero[0].Name}, {row.First[0].Name}", $"{row.Zero[0].Name}, {row.First[1].Name}");

                            string f1 = ComputeOut.P_GT(row.Zero[0], row.First[0], out double res1);
                            string f2 = ComputeOut.P_GT(row.Zero[0], row.First[1], out double res2);

                            row.DirectFormula = $"{f1} + {f2}";
                            row.DirectResult = res1 + res2;
                            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.First[0], row.First[1] }, lc.OutFormat.Rtf);
                            break;
                        }
                    default:
                        return string.Format(PluggersRes.method_cgv_error_4, row.Locus.Name);
                }
            }
            else // Локус ребенка гетерозиготен
            {
                switch (zf.CompareResult)
                {
                    case CCR.GM_GT_INTERSECT:
                        // ab | aa | an или
                        // ab | bb | bn
                        {
                            // Проверяемый родитель должен иметь аллель из гомозиготного профиля прародителя
                            if (!row.Second.Any(n => n.Id == zf.GmGt.Item1[0].Id))
                                return string.Format(PluggersRes.method_cgv_error_1, row.Locus.Name, zf.GmGt.Item1[0].Name);

                            //pa(2 – pa) | pb(2-pb), если гомозиготен b
                            row.DirectFormula = ComputeOut.P_GA(zf.GmGt.Item1[0], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { zf.GmGt.Item1[0] }, lc.OutFormat.Rtf);

                            break;
                        }
                    case CCR.GT_EQUAL:
                        // ab | ab | an or bn
                        {
                            // Локус предполагаемого родителя должен иметь или a или b 
                            if (!RC.HaveAnyAllelies(row.Zero, row.Second))
                                return string.Format(PluggersRes.method_cgv_error_3, row.Locus.Name, row.Zero[0].Name, row.Zero[1].Name);

                            // (pa + pb) × (2 – (pa + pb))
                            row.DirectFormula = ComputeOut.P_CAP(zf.First[0], zf.First[1], out double res);
                            row.DirectResult = res;
                            row.Freq = ComputeOut.Freq(new List<Allele> { zf.First[0], zf.First[1] }, lc.OutFormat.Rtf);

                            break;
                        }
                    case CCR.GT_INTERSECT:
                        // ab | ac | an или bc
                        {
                            // Локус предполагаемого родителя должен иметь аллели an или bc 
                            if (!(row.Second.Any(n=>n.Id == zf.Common[0].Id) || RC.Have_AandB(row.Second, zf.Diff[0], zf.Diff[1])))
                                return string.Format(PluggersRes.method_cgv_error_6, row.Locus.Name, 
                                    zf.Common[0].Name,
                                    $"{zf.Diff[0].Name}, {zf.Diff[1].Name}");

                            //pa(2 – pa) + 2pb pc
                            string f1 = ComputeOut.P_GA(zf.Common[0], out double res1);
                            string f2 = ComputeOut.P_GT(zf.Diff[0], zf.Diff[1], out double res2);
                            row.DirectFormula = $"{f1} + {f2}";
                            row.DirectResult = res1 + res2;
                            row.Freq = ComputeOut.Freq(new List<Allele> { zf.Common[0], zf.Diff[0], zf.Diff[1] }, lc.OutFormat.Rtf);

                            break;
                        }
                    case CCR.GM_GT_NOT_INTERSECT:
                        // ab | cc | ac or bc
                        {
                            // Предполагаемый родитель должен иметь локус ac или bc
                            if (!(RC.Have_AandB(row.Second, row.Zero[0], row.First[0]) || RC.Have_AandB(row.Second, row.Zero[1], row.First[0])))
                                return string.Format(PluggersRes.method_cgv_error_3, row.Locus.Name,
                                    $"{row.Zero[0].Name}, {row.First[0].Name}", $"{row.Zero[1].Name}, {row.First[0].Name}");

                            // 2pa pc + 2pb pc
                            string f1 = ComputeOut.P_GT(zf.First[0], zf.Second[0], out double res1);
                            string f2 = ComputeOut.P_GT(zf.First[1], zf.Second[0], out double res2);
                            row.DirectFormula = $"{f1} + {f2}";
                            row.DirectResult = res1 + res2;
                            row.Freq = ComputeOut.Freq(new List<Allele> { zf.First[0], zf.First[1], zf.Second[0] }, lc.OutFormat.Rtf);

                            break;
                        }
                    case CCR.GT_NOT_INTERSECT:
                        // ab | cd | ac, ad, bc, bd
                        {
                            bool b1 = RC.Have_AandB(row.Second, zf.First[0], zf.Second[0]);
                            bool b2 = RC.Have_AandB(row.Second, zf.First[0], zf.Second[1]);
                            bool b3 = RC.Have_AandB(row.Second, zf.First[1], zf.Second[0]);
                            bool b4 = RC.Have_AandB(row.Second, zf.First[1], zf.Second[1]);
                            if (!(b1 || b2 || b3 || b4))
                                return string.Format(PluggersRes.method_cgv_error_5, row.Locus.Name,
                                    $"{zf.First[0].Name}, {zf.Second[0].Name} или " +
                                    $"{zf.First[0].Name}, {zf.Second[1].Name} или " +
                                    $"{zf.First[1].Name}, {zf.Second[0].Name} или " +
                                    $"{zf.First[1].Name}, {zf.Second[1].Name}");

                            // 2pa pc + 2pa pd + 2pb pc + 2pb pd
                            string f1 = ComputeOut.P_GT(zf.First[0], zf.Second[0], out double res1);
                            string f2 = ComputeOut.P_GT(zf.First[0], zf.Second[1], out double res2);
                            string f3 = ComputeOut.P_GT(zf.First[1], zf.Second[0], out double res3);
                            string f4 = ComputeOut.P_GT(zf.First[1], zf.Second[1], out double res4);
                            row.DirectFormula = $"{f1} + {f2} + {f3} + {f4}";
                            row.DirectResult = res1 + res2 + res3 + res4;
                            row.Freq = ComputeOut.Freq(new List<Allele> { zf.First[0], zf.First[1], zf.Second[0], zf.Second[1] }, lc.OutFormat.Rtf);

                            break;
                        }
                    
                    default:
                        return string.Format(PluggersRes.method_cgv_error_4, row.Locus.Name);
                }
            }
            return result;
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
                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile?.Name)
                .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
        }

    }
}
