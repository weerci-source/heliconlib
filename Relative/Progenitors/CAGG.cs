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

namespace Relative.Progenitors
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR) — [1] стр.113
    /// </summary>
    public class CAGG : IComputeMethod
    {
        public CAGG()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_allaged_parent_allaged_grndm_allaged_grandf;
            Type = RelativeCommon.TypeOfCompute.r_checked_person_allaged_parent_allaged_grndm_allaged_grandf;
            Ord = RelativeCommon.Ord.CAGG_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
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
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(4).Select(n => new Profile(n.Profile)).ToList();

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

                    // Получаем локусы родителя и прародителя 
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies).Concat(l3.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    CAGG_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CAGG_LR(ComputeRow row)
        {
            if (Locus.IsGM(row.Zero))
            {
                GenotypeComparer caa = new GenotypeComparer(row.Second, row.Third);

                switch (caa.CompareResult)
                {
                    case CCR.GM_EQUAL:
                    case CCR.GM_NOT_EQUAL:
                    case CCR.GM_GT_INTERSECT:
                    case CCR.GM_GT_NOT_INTERSECT:
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        break;
                    default:
                        {
                            List<Allele> cross = Locus.CommonAllelies(row.Second, row.Third);
                            if (cross.Count() > 0 && cross[0].Id == row.Zero[0].Id)
                            {
                                // 0,75
                                row.DirectFormula = $"0,75";
                                row.DirectResult = 0.75;
                            }
                            else
                            {
                                // 0.5
                                row.DirectFormula = "0,5";
                                row.DirectResult = 0.5;
                            }
                            break;
                        }
                }

                // Revers formula (pa(2 – pa))^2
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double rres1);
                row.ReversResult = rres1;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
            }
            else // Ребенок гетерозиготен
            {
                GenotypeComparer cc = new GenotypeComparer(row.First, row.Second);
                // Если генотипы родителя и ребенка совпадают ab | ab
                if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }))
                {
                    if (Locus.DiffAllelies(row.Zero.Concat(row.First), row.Second).Count() == 0 ||
                        cc.HaveGM_A(row.Zero[0]))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                    }
                    else if (Locus.CommonAllelies(row.First, row.Second).Count() > 0 && Locus.CommonAllelies(row.First, row.Third).Count() > 0)
                    {
                        row.DirectFormula = $"0,75";
                        row.DirectResult = 0.75;
                    }
                    else
                    {
                        row.DirectFormula = $"0,5";
                        row.DirectResult = 0.5;
                    }

                    _Reverse(row);
                }
                else // Если локус ребенка не равен локусу родителя ab | an
                {
                    if (Locus.CommonAllelies(row.Zero, row.Second).Count == 0 && Locus.CommonAllelies(row.Zero, row.Third).Count == 0)
                    {
                        row.DirectFormula = "-";
                        row.DirectResult = 1;
                        row.ReversFormula = "-";
                        row.ReversResult = 1;
                        return;
                    }

                    GenotypeComparer caa = new GenotypeComparer(row.Second, row.Third);
                    if (caa.HaveGM(out TGen gen))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;

                        _Reverse(row);
                    }
                    else if (Locus.CommonAllelies(row.Second, row.Third).Count() > 0 )
                    {
                        row.DirectFormula = $"0,75";
                        row.DirectResult = 0.75;

                        _Reverse(row);
                    }
                    else
                    {
                        row.DirectFormula = $"0,5";
                        row.DirectResult = 0.5;

                        _Reverse(row);
                    }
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

        private static void _Reverse(ComputeRow row)
        {
            // Revers formula 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
            string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
            string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
            string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double rres3);
            row.ReversFormula = $"2 * {ff1} * {ff2} - {ff3} * {ff3}";
            row.ReversResult = 2 * rres1 * rres2 - rres3 * rres3;
            row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
        }

        #endregion
    }
}
