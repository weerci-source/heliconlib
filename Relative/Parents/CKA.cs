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
using static LiteGL.Handlers.BuilderComparer;
using lc = LiteGL.Compute;

namespace Relative
{
    /// <summary>
    /// Метод расчета - ребенок, известный и один предполагаемый родитель CKA — [1] стр.76
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class CKA : IComputeMethod
    {
        public CKA()
        {
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _P[ComputeFields.First].Caption = PluggersRes.r_known_parent_name;
            _P[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            _P.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_known_parent_name;
            _LR[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            _LR[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            _LR[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            _LR.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_child_known_alleged;
            Type = RC.TypeOfCompute.r_child_known_alleged;
            Ord = RC.Ord.CKA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_known_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        private readonly Fields _P;
        private readonly Fields _LR;

        public override Fields Fields
        {
            get
            {
                Fields res = ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P ? _P : _LR;
                return res;
            }
        }

        /// <summary>
        /// Один известный и один предполагаемый родитель
        /// </summary>
        public override void Compute(ComputeTable ct)
        {
            /*  
               N   |   Ребенок(C)  |   Известный   |Предполагаемый |   Формула прямая  |   Формула обратная
               1   |   aa          |   an          |   an          |       1           |   pa(2 – pa)
               2   |   ab          |   an(n!=b)    |   bn          |       1           |   pb(2 – pb)
               3   |   ab          |   ab          |   an(bn)      |       1           |   (pa + pb) * (2 – (pa + pb))
           */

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

                    // Получаем локусы известного и предполагаемого родителей
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);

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
                    Debug.WriteLine("Известный родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Предполагаемый родитель: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Проверка мутаций. Разница аллелей между ребенком и двумя родителями не должна быть больше нуля 
                    IEnumerable<Allele> isMut = RC.HasMutCAs(profiles[0], new List<Profile> { profiles[1], profiles[2] }, item);

                    row.IsMutant = isMut.Count() > 0;
                    if (row.IsMutant && ct.Diff + 1 /*Мутированный локус еще не внесен в таблицу, но уже есть*/ > Common.Settings.MutationCount)
                    {
                        ct.Clear();
                        ct.Reason = new List<string> { PluggersRes.error_count_mutation };
                        return;
                    }

                    if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                    {
                        if (row.IsMutant)
                        {
                            ct.Clear();
                            ct.Reason = new List<string> { PluggersRes.error_no_mutation_compute };
                            return;
                        }
                        CKA_P(row);
                    }
                    else
                    {
                        if (row.IsMutant)
                            CKA_LR_MUT(row);
                        else
                            CKA_LR(row);
                    }

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);
            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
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
            }
            else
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
        }

        public override void Report(ComputeTable ct)
        {
            ComputeOptionType optionType = ComputeCommon.SelectedOptionsType(this);

            if (optionType == ComputeOptionType.P)
                new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[2]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name));
            else
                new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type + optionType)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[2]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
        }

        public static void CKA_P(ComputeRow row)
        {
            int c_count = row.Zero.Count();

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                row.DirectFormula = ComputeOut.OKOP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.DirectResult = row.Zero.ElementAt(0).Freq * (2 - row.Zero.ElementAt(0).Freq);

                // Частоты аллелей ребенка 
                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else
            {
                IEnumerable<Allele> a = row.Zero.Except(row.First, new AlleleIdNameComparer());
                if (a.Count() == 1)
                {
                    //Если совпадение с известным родителем по одному аллелю, то вычисляем по аллелю второго родителя
                    row.DirectFormula = ComputeOut.OKOP(a.ElementAt(0), null, lc.OutFormat.Rtf);
                    row.DirectResult = (a.ElementAt(0).Freq * (2 - (a.ElementAt(0).Freq)));
                    row.Freq = ComputeOut.Freq(new List<Allele> { a.ElementAt(0) }, lc.OutFormat.Rtf);
                }
                else
                {
                    row.DirectFormula = ComputeOut.OKOP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                    row.DirectResult = (row.Zero.ElementAt(0).Freq + row.Zero.ElementAt(1).Freq) * (2 - (row.Zero.ElementAt(0).Freq + row.Zero.ElementAt(1).Freq));

                    row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
                }


            }
        }

        private void CKA_LR(ComputeRow row)
        {
            int c_count = row.Zero.Count();

            row.DirectFormula = "{\\fs21\\i 1}";
            row.DirectResult = 1;

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                //pa(2 – pa)
                row.ReversFormula = ComputeOut.OKOP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.ReversResult = row.Zero.ElementAt(0).Freq * (2 - row.Zero.ElementAt(0).Freq);

                // Частоты аллелей ребенка 
                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else
            {
                double pa = row.Zero.ElementAt(0).Freq;
                double pb = row.Zero.ElementAt(1).Freq;
                // Если локусы ребенка и известного родителя совпадают
                if (RC.IsEqualAllele(new List<List<Allele>> { row.Zero, row.First }))
                {
                    row.ReversFormula = ComputeOut.OKOP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                    row.ReversResult = (pa + pb) * (2 - (pa + pb));
                    // Частоты аллелей 
                    row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero.ElementAt(0), row.Zero.ElementAt(1) }, lc.OutFormat.Rtf);

                }
                else
                {
                    Allele diffAllele = RC.MinusAllelies(new List<List<Allele>> { row.Zero }, new List<List<Allele>> { row.First }).FirstOrDefault();
                    row.ReversFormula = ComputeOut.OKOP(diffAllele, null, lc.OutFormat.Rtf);
                    row.ReversResult = diffAllele.Freq * (2 - diffAllele.Freq);
                    // Частоты аллелей 
                    row.Freq = ComputeOut.Freq(new List<Allele> { diffAllele }, lc.OutFormat.Rtf);
                }
            }
        }

        private void CKA_LR_MUT(ComputeRow row)
        {
            int c_count = row.Zero.Count();

            // Мутация в известном родителе
            bool mutInKnown = !new GC(row.Zero, row.First).IsIntersect;
            string pMut = $@"{{\fs21\i {ComputeOut.p_mut()}}}";

            row.DirectFormula = row.IsMutant ? pMut : "{\\fs21\\i 1}";
            row.DirectResult = row.IsMutant ? row.Locus.Mutant : 1;

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                string f = ComputeOut.OKOP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                double res = row.Zero.ElementAt(0).Freq * (2 - row.Zero.ElementAt(0).Freq);
                row.ReversFormula = mutInKnown ? $"{pMut}*{f}" : f;
                row.ReversResult = mutInKnown ? row.Locus.Mutant * res : res;

                // Частоты аллелей 
                row.Freq = ComputeOut.Freq(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }, lc.OutFormat.Rtf);

                return;
            }

            // Ребенок гетерозиготен и локусы ребенка и известного родителя совпадают
            if (c_count > 1 & RC.IsEqualAllele(new List<List<Allele>> { row.Zero, row.First }))
            {
                double pa = row.Zero.ElementAt(0).Freq;
                double pb = row.Zero.ElementAt(1).Freq;

                row.ReversFormula = ComputeOut.OKOP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                row.ReversResult = (pa + pb) * (2 - (pa + pb));

                // Частоты аллелей 
                row.Freq = ComputeOut.Freq(new List<Allele> {
                        new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant },
                        row.Zero.ElementAt(0), row.Zero.ElementAt(1)}, lc.OutFormat.Rtf);

                return;

            }

            // Если ребенок гетерозиготен и локусы извесного родителя и ребенка пересекаются
            if (c_count > 1)
            {
                Allele diffAllele = RC.MinusAllelies(new List<List<Allele>> { row.Zero }, new List<List<Allele>> { row.First }).FirstOrDefault();

                string f = ComputeOut.OKOP(diffAllele, null, lc.OutFormat.Rtf);
                double res = diffAllele.Freq * (2 - diffAllele.Freq);

                row.ReversFormula = mutInKnown ? $"{pMut}*{f}" : f;
                row.ReversResult = mutInKnown ? row.Locus.Mutant * res : res;

                // Частоты аллелей 
                row.Freq = ComputeOut.Freq(new List<Allele> {
                        new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant },
                        diffAllele}, lc.OutFormat.Rtf);

                return;

            }

        }
    }
}

