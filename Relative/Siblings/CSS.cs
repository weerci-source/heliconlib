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
            Type = RelativeCommon.TypeOfCompute.r_checked_person_alaged_sibling_allaged_sibling;
            Ord = RelativeCommon.Ord.CSS_ORD;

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
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null)
                        continue;

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies));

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
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.First, row.Second }))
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
            GenotypeComparer ccFS = new GenotypeComparer(row.First, row.Second);
            GenotypeComparer ccZF = new GenotypeComparer(row.Zero, row.First);
            if (Locus.IsGM(row.Zero))
            {
                // Если локусы сиблингов не пересекаются aa | ab | cc or cd
                if (ccFS.CompareResult == CCR.GT_NOT_INTERSECT)
                {
                    _ResultZero(row);
                    return;
                }

                if (ccFS.HaveGM_A(row.Zero[0])) // aa | aa | any
                {
                    // 1
                    row.DirectFormula = "1";
                    row.DirectResult = 1;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
                }
                else if (ccFS.HaveGM(out TGen gen) && Locus.CommonAllelies(gen.g1, row.Zero).Count() == 0)
                {   // aa | bb | ab
                    // Если локус одного из сиблингов гомозиготен и не совпадает с локусом проверяемого лица
                    // (2pa pb × 2pa pb) / (2pb (2 – pb) × 2pa pb)
                    string f1 = ComputeOut.P_GA(gen.g1[0], out double res1);                // pb (2 - pb)
                    string f2 = ComputeOut.P_GT(row.Zero[0], gen.g1[0], out double res2);   // 2 pa pb
                    row.DirectFormula = $"(2 * {f2} * {f2}) / (2 * {f1} * {f2})";
                    row.DirectResult = (2 * res2 * res2) / (2 * res1 * res2);

                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], gen.g1[0] }, lc.OutFormat.Rtf);

                }
                else if (ccFS.CompareResult == CCR.GT_INTERSECT && ccFS.Common[0].Id == row.Zero[0].Id)
                {   // aa |ab | ac
                    // Локусы сиблингов пересекаются по гомозиготному локусу проверяемого лица
                    // (2 × 2pa pb × 2pa pc) / (2pa(2 – pa) × 2pb pc + 2 × 2pa pb × 2pa pc)
                    string f1 = ComputeOut.P_GA(row.Zero[0], out double res1);                  // pa(2 – pa)
                    string f2 = ComputeOut.P_GT(row.Zero[0], ccFS.Diff[0], out double res2);    // 2pa pb
                    string f3 = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res3); // 2pa pc
                    string f4 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Diff[1], out double res4);   // 2pb pc

                    row.DirectFormula = $"(2 * {f1} * {f3}) / (2 * {f1} * {f4} + 2 * {f2} * {f3})";
                    row.DirectResult = (2 * res1 * res3) / (2 * res1 * res4 + 2 * res2 * res3);

                    row.Freq = ComputeOut.Freq(new List<Allele> { ccFS.Common[0], ccFS.Diff[0], ccFS.Diff[1] }, lc.OutFormat.Rtf);
                }
                else
                {
                    // aa | ab | bc
                    // (2 × 2pa pb × 2pa pc) / (2pb(2 – pb) × 2pa pc + 2 × 2pa pb × 2pb pc)

                    string f1 = ComputeOut.P_GA(ccFS.Common[0], out double res1);                   // pb(2 – pb)
                    string f2 = ComputeOut.P_GT(row.Zero[0], ccFS.Common[0], out double res2);      // 2pa pb
                    string f3 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Diff[1], out double res3);       // 2pa pc
                    string f4 = ComputeOut.P_GT(ccFS.Common[0], ccFS.Diff[1], out double res4);     // 2pb pc

                    row.DirectFormula = $"(2 * {f1} * {f3}) / (2 * {f1} * {f4} + 2 * {f2} * {f3})";
                    row.DirectResult = (2 * res1 * res3) / (2 * res1 * res4 + 2 * res2 * res3);

                    row.Freq = ComputeOut.Freq(new List<Allele> { ccFS.Common[0], ccFS.Diff[0], ccFS.Diff[1] }, lc.OutFormat.Rtf);

                }

                _ReverceGM(row);
            }
            else // Проверяемое лицо гетерозиготно
            {

                if (Locus.CommonAllelies(row.Zero, row.First).Count() == 0 || 
                    Locus.CommonAllelies(row.Zero, row.Second).Count() == 0)
                {
                    // ab | Любой кроме an или bn | Любой кроме an или bn
                    // Если у проверяемого лица нет пересечений с сиблинками
                    _ResultZero(row);
                    return;
                }

                if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }) || 
                    Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.Second }))
                {
                    // ab | ab | Любой
                    // Если генотипы проверяемого лица и одного из сиблингов полностью совпадают 
                    row.DirectFormula = "1";
                    row.DirectResult = 1;
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);

                    _ReverceGT(row);
                    return;
                }
                if (ccFS.HaveGM(out TGen gen)) 
                {
                    // Сиблинги меют гомозиготный генотип рассмотрим три случая:
                    // 1. aa | ac
                    // 2. aa | bn 
                    // 3. aa | cc или cd
                    // (2 × 2pa pc × 2pb pc) / (2pc(2 – pc) × 2pa pc)

                    // Находим у ребенка аллель не совпадающий с гомозиготным аллелм сиблинга
                    Allele b = Locus.DiffAllelies(row.Zero, gen.g1)[0];

                    // Если b не содержиться в гетерозиготном локусе сиблинга -> ab | aa | ac
                    //if (Locus.CommonAlleliesList(gen.g2, new List<Allele> { b }))
                    //{

                    //}

                    string f1 = ComputeOut.P_GT(gen.g2[0], gen.g1[0], out double res1);         // 2pa pc       1
                    string f2 = ComputeOut.P_GT(row.Zero[1], gen.g1[0], out double res2);       // 2pb pc       2
                    string f3 = ComputeOut.P_GA(gen.g1[0], out double res3);                    // pc(2 – pc)   3

                    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f1})";
                    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res1);

                    row.Freq = ComputeOut.Freq(new List<Allele> { gen.g2[0], row.Zero[1], gen.g1[0] }, lc.OutFormat.Rtf);

                    _ReverceGT(row);

                    return;
                }

                //if (Locus.DiffAllelies(row.First.Concat(row.Second), row.Zero).Count() == 1) // Сиблинги минус проверяемое лицо = 1
                //{
                //    // (2 × 2pa pb × 2pa pc + 2 × 2pa pb × 2pb pc +2 × 2pa pc × 2pb pc) / (2pc(2 – pc) × 2pa pb + 2 × 2pa pc × 2pb pc)
                //    string f1 = ComputeOut.P_GA(ccFS.Common[0], out double res1);                 // pc(2 – pc)   1
                //    string f2 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Common[0], out double res2);     // 2pa pc       2
                //    string f3 = ComputeOut.P_GT(ccFS.Diff[1], ccFS.Common[0], out double res3);     // 2pb pc       3
                //    string f4 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Diff[1], out double res4);       // 2pa pb       4

                //    row.DirectFormula = $"(2 * {f4} * {f2} + 2 * {f4} * {f3} + 2 * {f2} * {f3}) / (2 * {f1} * {f4} + 2 * {f2} * {f3})";
                //    row.DirectResult = (2 * res4 * res2 + 2 * res4 * res3 + 2 * res2 * res3) / (2 * res1 * res4 + 2 * res2 * res3);

                //    row.Freq = ComputeOut.Freq(new List<Allele> { ccFS.Common[0], ccFS.Diff[0], ccFS.Diff[1] }, lc.OutFormat.Rtf);

                //    _ReverceGT(row);

                //    return;
                //}

                //if (Locus.DiffAllelies(row.First.Concat(row.Second), row.Zero).Count() == 2) // Сиблинги минус проверяемое лицо = 2
                //{
                //    // (2 × 2pa pd × 2pb pc) / (2 × 2pa pb × 2pc pd + 2 × 2pa pd × 2pb pc)
                //    string f1 = ComputeOut.P_GT(row.First[0], row.Second[1], out double res1);  // 2pa pd       1
                //    string f2 = ComputeOut.P_GT(row.Second[0], row.First[1], out double res2);  // 2pb pc       2
                //    string f3 = ComputeOut.P_GT(row.First[0], row.Second[0], out double res3);  // 2pa pb       3
                //    string f4 = ComputeOut.P_GT(row.First[1], row.Second[1], out double res4);  // 2pc pd       4

                //    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f4} + 2 * {f1} * {f2})";
                //    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res4 + 2 * res1 * res2);

                //    row.Freq = ComputeOut.Freq(new List<Allele> { row.First[0], row.Second[0], row.First[1], row.Second[1] }, lc.OutFormat.Rtf);

                //    _ReverceGT(row);

                //    return;
                //}
                
                //if (Locus.DiffAllelies(row.First.Concat(row.Second), row.Zero).Count() == 3) // Пересечение сиблингов Diff = 3
                //{
                //    //(2 × 2pa pd × 2pb pc) / (2pc(2 – pc) × 2pa pd + 2 × 2pa pc × 2pc pd)
                //    string f1 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Diff[1], out double res1);   // 2pa pd       1
                //    string f2 = ComputeOut.P_GT(row.Zero[1], ccFS.Common[0], out double res2);  // 2pb pc       2
                //    string f3 = ComputeOut.P_GA(ccFS.Common[0], out double res3);               // pc(2 – pc)   3
                //    string f4 = ComputeOut.P_GT(ccFS.Diff[0], ccFS.Common[0], out double res4); // 2 pa pc      4
                //    string f5 = ComputeOut.P_GT(ccFS.Common[0], ccFS.Diff[1], out double res5); //2 pc pd

                //    row.DirectFormula = $"(2 * {f1} * {f2}) / (2 * {f3} * {f1} + 2 * {f4} * {f5})";
                //    row.DirectResult = (2 * res1 * res2) / (2 * res3 * res1 + 2 * res4 * res5);

                //    row.Freq = ComputeOut.Freq(new List<Allele> { ccFS.Diff[0], ccFS.Diff[1], ccFS.Common[0], ccFS.Diff[1] }, lc.OutFormat.Rtf);

                //    _ReverceGT(row);
                //}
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
