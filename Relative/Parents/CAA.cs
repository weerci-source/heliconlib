using LiteGL;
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

    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Метод расчета - ребенок и два предполагаемых родителя
    /// </summary>
    public class CAA : IComputeMethod
    {
        public CAA()
        {
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _P[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _P[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            _P.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _LR[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            _LR.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });
            _LR[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            _LR[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;

            _PP = new Fields();
            _PP[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _PP[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _PP[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            _PP.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR, ComputeOptionType.PP }, true);

            Caption = PluggersRes.r_child_alleged_alleged;
            Type = RC.TypeOfCompute.r_child_alleged_alleged;
            Ord = RC.Ord.CAA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        private readonly Fields _P;
        private readonly Fields _LR;
        private readonly Fields _PP;


        public override Fields Fields
        {
            get
            {
                switch (ComputeCommon.SelectedOptionsType(this))
                {
                    case ComputeOptionType.LR:
                        return _LR;
                    case ComputeOptionType.PP:
                        return _PP;
                    default:
                        return _P;
                }
            }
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

                    // Получаем локусы предполагаемых родителей
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null)
                        continue;

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<List<Allele>> { item.Allelies.ToList(), l1.Allelies.ToList(), l2.Allelies.ToList() });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder()
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель_1: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель_2: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Проверка наличия мутаций с первым предполагаемым родителем
                    IEnumerable<Allele> isMut = RC.HasMutCAs(profiles[0], new List<Profile> { profiles[1], profiles[2] }, item);

                    row.IsMutant = isMut.Count() > 0;
                    if (row.IsMutant && ct.Diff + 1 /*Мутированный локус еще не внесен в таблицу, но уже есть*/ > Common.Settings.MutationCount)
                    {
                        ct.Clear();
                        ct.Reason = new List<string> { PluggersRes.error_count_mutation };
                        return;
                    }

                    switch (ComputeCommon.SelectedOptionsType(this))
                    {
                        case ComputeOptionType.LR:
                            CAA_R(row);
                            break;
                        case ComputeOptionType.PP:
                            if (row.IsMutant)
                            {
                                ct.Clear();
                                ct.Reason = new List<string> { PluggersRes.error_no_mutation_compute };
                                return;
                            };

                            CAA_PP(row);
                            break;
                        default:
                            {
                                if (row.IsMutant)
                                {
                                    ct.Clear();
                                    ct.Reason = new List<string> { PluggersRes.error_no_mutation_compute };
                                    return;
                                };

                                CAA_P(row);
                                break;
                            }
                    }

                    Debug.WriteLine($"Direct result: {row.DirectResult:0.0000}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult:0.0000}");
                    Debug.WriteLine($"Reverse result: {ct.Diff}");
                    Debug.WriteLine("");

                    ct.Add(row);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);
                }

                Debug.WriteLine($"Total direct result: {ct.Direct:0.0000}");
                Debug.WriteLine($"Total invert direct result: {ct.InvertDirect:0.0000}");
                Debug.WriteLine($"Total revers result: {ct.Reverse:0.0000}");
                Debug.WriteLine($"Total LR result: {ct.LR:0.0000}");
                Debug.WriteLine($"Diff: {ct.Diff}");
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);

            switch (ComputeCommon.SelectedOptionsType(this))
            {
                case ComputeOptionType.LR:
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
                        break;
                    }
                case ComputeOptionType.PP:
                    {
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"\prod {}_{i=1}^nQ_i" },
                            DirectResult = ct.Direct,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = PluggersRes.r_frequency_multiplication
                        });
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"PI=1/\prod {}_{i=1}^nQ_i" },
                            DirectResult = ct.InvertDirect,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = PluggersRes.r_paternity_index
                        });
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"PP=[1/(1+\prod {}_{i=1}^nQ_1)] \times100 \%" },
                            DirectResult = ct.Probability,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = PluggersRes.r_probability_of_paternity,
                            obj3 = "Third"
                        });
                        break;
                    }
                default:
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
                        break;
                    }
            }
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
                    );
                return;
            }

            if (ct.Mutants.Count() > 0)
            {
                string mutantLocuses = ct.Mutants.Select(n => n.Locus.Name).Aggregate((n, next) => $"{n} {next}");
                int totalLocuses = ct.Items.Count() - 2;
                int notMutantLocuses = totalLocuses - ct.Mutants.Count();

                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_caa_mut_lr)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR))
                    .Replace(ReportToWord.D_MUTANT, mutantLocuses)
                    .Replace(ReportToWord.D_COUNT_LOCUS_TOTAL, totalLocuses.ToString())
                    .Replace(ReportToWord.D_NOT_MUTANT_COUNT, notMutantLocuses.ToString())
                    );
                return;
            }

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.LR)
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_caa_lr)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR))
                    );
                return;
            }

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.PP)
            {
                string res = Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_caa_pp);
                new ReportToWord().Upload(res?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTablePP(ct))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                .Replace(ReportToWord.D_PROBABILITY_PERCENT, RtfExcelOut.PersentToReport(ct.Probability))
                .Replace(ReportToWord.D_COUNT_LOCUS_TOTAL, $"{ct.Items.Count - 3}"));
                return;
            }
        }

        /// <summary>
        /// Расчет ведется только по аллелями ребенка
        /// </summary>
        /// <param name="row"></param>
        public static void CAA_P(ComputeRow row)
        {
            /*  
                N   |   Ребенок(C)  |   Родитель 1  |   Родитель 2  |   Формула 
                1   |   aa          |   an          |   an          |   (pa*(2 – pa))^2
                2   |   ab          |   an          |   bn          |   2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
            */

            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус
            {
                row.DirectResult = Math.Pow(pa * (2 - pa), 2);
                row.DirectFormula = ComputeOut.TPP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectResult = 2 * pa * (2 - pa) * pb * (2 - pb) - 2 * pa * pb * 2 * pa * pb;
                row.DirectFormula = ComputeOut.TPP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }

        private void CAA_PP(ComputeRow row)
        {
            CAA_P(row);
        }

        /// <summary>
        /// Отношение вероятностей для метода расчета - ребенок и два предполагаемых родителя
        /// </summary>
        /// <param name="row"></param>
        public static void CAA_R(ComputeRow row)
        {
            /*
             * Методичка, стр. 79
             * Две гипотезы:
             * 1. Пара является родителями ребенка 
             * 2. Родителями ребенка являются два предполагаемых родителя

                N   |   Ребенок(C)  |   Родитель 1  |   Родитель 2  | Формула прямая|   Формула обратная
                1   |   aa          |   an          |   an          |   1 или pm    |   (pa*(2 – pa))^2
                2   |   ab          |   an          |   bn          |   1 или pm    |   2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
                , где pm - вероятность мутации
             */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.p_mut() : "{\\fs21\\i 1}";
                row.DirectResult = row.IsMutant ? row.Locus.Mutant : 1;
                row.ReversResult = Math.Pow(pa * (2 - pa), 2);
                row.ReversFormula = ComputeOut.TPP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Take(1)
                        .Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } })
                        .ToArray(), lc.OutFormat.Rtf) :
                    ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.p_mut() : "{\\fs21\\i 1}";
                row.DirectResult = row.IsMutant ? row.Locus.Mutant : 1;
                row.ReversResult = 2 * pa * (2 - pa) * pb * (2 - pb) - 2 * pa * pb * 2 * pa * pb;
                row.ReversFormula = ComputeOut.TPP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero
                    .Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } })
                    .ToArray(), lc.OutFormat.Rtf) :
                    ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }

    }
}
