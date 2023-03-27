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
    /// <summary>
    /// Метод расчета: ребенок и один предполагаемый родитель CA [1] стр.17
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class CA : IComputeMethod
    {

        public CA ShallowCopy => (CA)this.MemberwiseClone();

        /// <summary>
        /// Метод расчета: ребенок и один предполагаемый родитель
        /// </summary>
        public CA()
        {
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _P[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _P.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _LR[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            _LR[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            _LR.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            _PP = new Fields();
            _PP[ComputeFields.Zero].Caption = PluggersRes.profile_name;
            _PP[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _PP.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });


            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR, ComputeOptionType.PP }, true);

            Caption = Common.Res.CognationPresenter_MethodOneParent;
            Type = RC.TypeOfCompute.r_child_alleged;
            Ord = RC.Ord.CA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name}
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
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(2).Select(n => new Profile(n.Profile)).ToList();

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)).Count() != 0)
                    return;

                // Проверка вомзожности появления текущего набора локусов у детей по локусам их родителей
                if ((ct.Reason = RC.CheckParentChildLocuses(profiles, this)).Count() != 0)
                    return;

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локус предполагаемого родителя, по имени локуса ребенка
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Если локус у родителя не найден - пропускаем такой локус. Расчет ведется только по совпадающим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<List<Allele>> { item.Allelies.ToList(), l1.Allelies.ToList() });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты ребенка: " + row.Zero.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты родителя: " + row.First.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));

                    // Проверка наличия мутаций - генотипы ребенка и родителя должны пересекаться
                    IEnumerable<Allele> mut = RC.HasMutCAs(profiles[0], new List<Profile> { profiles[1] }, item);

                    row.IsMutant = mut.Count() > 0;
                    if (row.IsMutant && ct.Diff + 1 /*Мутированный локус еще не внесен в таблицу, но уже есть*/ > Common.Settings.MutationCount)
                    {
                        ct.Clear();
                        ct.Reason = new List<string> { PluggersRes.error_count_mutation };
                        return;
                    }

                    switch (ComputeCommon.SelectedOptionsType(this))
                    {
                        case ComputeOptionType.LR:
                            CA_LR(row);
                            break;
                        case ComputeOptionType.PP:
                            CA_PP(row);
                            break;
                        default:
                            CA_D(row);
                            break;
                    }

                    //Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    //Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
                    //Debug.WriteLine($"Freuqency: {row.Freq}");

                    ct.Add(row);

                    Debug.WriteLine($"Total result: {ct.Direct:E3}");
                    Debug.WriteLine($"Diff: {ct.Diff}");
                    Debug.WriteLine("");

                }
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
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
                            obj2 = PluggersRes.r_kinship_index
                        });
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"PP=[1/(1+\prod {}_{i=1}^nQ_1)] \times100 \%" },
                            DirectResult = ct.Probability,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = PluggersRes.r_probability_of_identity,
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
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name));
                return;
            };

            if (ct.Mutants.Count() > 0)
            {
                string mutantLocuses = ct.Mutants.Select(n => n.Locus.Name).Aggregate((n, next) => $"{n} {next}");
                int totalLocuses = ct.Items.Count() - 2;
                int notMutantLocuses = totalLocuses - ct.Mutants.Count();

                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_ca_mut_lr)?
                                   .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                                   .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                                   .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                                   .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                                   .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                                   .Replace(ReportToWord.D_MUTANT, mutantLocuses)
                                   .Replace(ReportToWord.D_COUNT_LOCUS_TOTAL, $"{totalLocuses}")
                                   .Replace(ReportToWord.D_NOT_MUTANT_COUNT, $"{notMutantLocuses}")
                                   .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
                return;
            }

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.LR)
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.report_ca_lr)?
                                   .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                                   .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                                   .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                                   .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                                   .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                                   .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
                return;
            }

            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.PP)
            {
                string res = Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_ca_pp);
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
        /// Ребенок и один предполагаемый родитель, прямой метод расчета
        /// </summary>
        /// <param name="row"></param>
        public static void CA_D(ComputeRow row)
        {
            /*  
               N   |   Ребенок(C)  |   Родитель(R) |   Формула 
               1   |   aa          |   an          |   pa*(2 – pa)       
               2   |   ab          |   an или bn   | (pa+pb)*(2-(pa+pb)) 
            */
            Allele a = row.Zero.ElementAt(0);
            double res;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.P_GA_MUT(a, row.Locus.Mutant, out res) : ComputeOut.P_GA(a, out res);
                row.DirectResult = res;
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Take(1).Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.P_AB_MUT(a, row.Zero.ElementAt(1), row.Locus.Mutant, out res)
                    : ComputeOut.P_AB(a, row.Zero.ElementAt(1), out res);
                row.DirectResult = res;
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }

        /// <summary>
        /// Отношение вероятностей для метода расчета - Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        public static void CA_LR(ComputeRow row)
        {
            /*  Методичка стр. 57.
             *  Две гипотезы:
             *  1. Родителями являются предполагаемый родитель и неизвестное лицо
             *  2. Родителями являются два неизвестных лица
                
                aa  | an    | pa(2 – pa)                    | (pa(2 – pa))^2
                ab  | an    | pb(2 – pb)                    | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                ab  | ab    | (pa + pb) × (2 – (pa + pb))   | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb

            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectResult = row.IsMutant ? pa * (2 - pa) * row.Locus.Mutant : pa * (2 - pa);
                row.DirectFormula = row.IsMutant ?
                    ComputeOut.CAP_MUT(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf)
                    : ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);

                row.ReversResult = Math.Pow(pa * (2 - pa), 2);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), null);

                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Take(1).Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);

            }
            else // Локус гетерозиготный
            {
                if (row.IsMutant)
                {
                    row.DirectResult = (pa + pb) * (2 - (pa + pb)) * row.Locus.Mutant;
                    row.DirectFormula = ComputeOut.CAP_MUT(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                }
                else
                {
                    List<Allele> difs = row.Zero.Except(row.First, new AlleleNameComparer()).ToList();
                    if (difs.Count() == 0)
                    {
                        // Гетерозиготные  аллели у родителя и ребенка совпадают
                        row.DirectResult = (pa + pb) * (2 - (pa + pb));
                        row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                    }
                    else
                    {
                        row.DirectResult = difs[0].Freq * (2 - difs[0].Freq);
                        row.DirectFormula = ComputeOut.CAP(difs[0], null, lc.OutFormat.Rtf);
                    }
                }

                row.ReversResult = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), row.Zero.ElementAt(1));

                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);

            }
        }

        private void CA_PP(ComputeRow row)
        {
            CA_D(row);
        }

    }
}
