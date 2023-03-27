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
    /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR) CAGG — [1] стр.113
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
            Type = RC.TypeOfCompute.r_checked_person_allaged_parent_allaged_grndm_allaged_grandf;
            Ord = RC.Ord.CAGG_ORD;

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

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по проверяемому лицу*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3?.SetValue(LiteGL.Core.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    // Отмечаем общие аллели
                    RC.SetIsMatchedRelative(item.Allelies, l1.Allelies.Concat(l2.Allelies).Concat(l3.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                    };

                    // Проверка наличия мутаций - генотипы проверяемого лица и предполагаемого родителя должны пересекаться
                    IEnumerable<Allele> mut = RC.HasMutCAs(profiles[0], new List<Profile> { profiles[1] }, item);

                    row.IsMutant = mut.Count() > 0;
                    if (row.IsMutant && ct.Diff + 1 /*Мутированный локус еще не внесен в таблицу, но уже есть*/ > Common.Settings.MutationCount)
                    {
                        ct.Clear();
                        ct.Reason = new List<string> { PluggersRes.error_count_mutation };
                        return;
                    }

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Бабушка (дедушка): " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("");

                    CAGG_LR(row);

                    ct.Add(row);
                    Debug.WriteLine(mut.Count());
                    Debug.WriteLine(ct.Mutants.Count());
                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CAGG_LR(ComputeRow row)
        {

            // Если проверяемый локус гомозиготен
            if (RC.IsGM(row.Zero))
            {
                // Revers formula (pa(2 – pa))^2 для всех случаев одинакова
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double rres1);
                row.ReversResult = rres1;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

                GC st = new GC(row.Second, row.Third);
                GC zf = new GC(row.Zero, row.First);

                // Если локус проверяемого лица и предполагаемого родителя имеют пересечение
                if (zf.IsIntersect)
                {
                    // Если в один из локусов предполагаемого прародителя совпадает с проверяемым лицом
                    // aa | an | aa | any
                    if (st.HaveGM_A(row.Zero[0]))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        return;
                    }

                    // Если локусы прародителей гетерозиготны и каждый имеет общий локус с проверяемым лицом
                    // aa | an | ab | an, where n != a
                    if (st.IsGT && st.HaveAll_A(row.Zero[0]))
                    {
                        row.DirectFormula = $"0,75";
                        row.DirectResult = 0.75;
                        return;
                    }

                    // Если локус одного из родителей не пересекается с прверяемым лицом
                    // aa | an | ab | любой кроме an
                    if (!st.HaveAll_A(row.Zero[0]))
                    {
                        row.DirectFormula = "0,5";
                        row.DirectResult = 0.5;
                    }
                }

            }
            else // Ребенок гетерозиготен
            {
                // Revers formula 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
                string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
                string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double rres3);
                row.ReversFormula = $"2 * {ff1} * {ff2} - {ff3} * {ff3}";
                row.ReversResult = 2 * rres1 * rres2 - rres3 * rres3;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);

                GC zf = new GC(row.Zero, row.First);
                GC st = new GC(row.Second, row.Third);


                // Если локусы проверяемого лица и предполагаемого родителя совпадают
                if (zf.Diff.Count == 0)
                {
                    // Если у прародителей есть гомозиготный локус совпадающий с любым из аллелей проверяемого лица или
                    // есть гетерозиготный локус совпадающий с ним
                    // ab | ab | aa or ab | any
                    if (st.HaveGM_AorB(row.Zero) || st.HaveGT_AB(row.Zero))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        return;
                    }

                    // Если каждый из локусов прародителей содержит аллель a или b
                    // ab | ab | an or bn, where n != a,b | an or bn, where n != an or bn
                    // случаи n != a,b отсекаются предыдущим условием
                    if (RC.CommonAllelies(row.Zero, row.Second).Count > 0 && RC.CommonAllelies(row.Zero, row.Third).Count > 0)
                    {
                        row.DirectFormula = $"0,75";
                        row.DirectResult = 0.75;
                        return;
                    }

                    // Если локусы прародителей не пересекаются
                    // ab | ab | an or bn, where n != a,b | Любой, кроме an или bn
                    if (!st.IsIntersect)
                    {
                        row.DirectFormula = $"0,5";
                        row.DirectResult = 0.5;
                        return;
                    }
                    return;
                };

                // Если локусы проверяемого лица и предполагаемого родителя пересекаются
                if (zf.IsIntersect)
                {
                    // У прародителя имеется гомозиготный локус содержащий непересекшуюся аллель проверяемого лица и предполагаемого родителя
                    // ab | an, где n ≠ b | bb | any
                    if (st.HaveGM_A(RC.MinusLocuses(row.Zero, row.First)[0]))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        return;
                    }

                    // Если локусы прародителей имеют оба общий аллель совпадающий с непересекшимся аллелем предполагаемого родителя
                    // и проверяемого лица
                    // ab | an, где n ≠ b | bn, где n ≠ b | bn, где n ≠ b
                    if (st.HaveAll_A(RC.MinusLocuses(row.Zero, row.First)[0]))
                    {
                        row.DirectFormula = $"0,75";
                        row.DirectResult = 0.75;
                        return;
                    }

                    // Если локус одного из прародителей пересекается по непересеченной аллели проверяемого лица и предполагаемого родителя,
                    // но локусы прародителей не сопадают
                    // ab | an, где n ≠ b | bn, где n ≠ b | Любой, кроме bn
                    if (st.HaveAny_A(RC.MinusLocuses(row.Zero, row.First)[0]))
                    {
                        row.DirectFormula = $"0,5";
                        row.DirectResult = 0.5;
                        return;
                    }

                    // Если оба прародителя не имеют общей аллели с непересекшимся аллелем проверяемого лица и предполагаемого родителя
                    // ab | an, где n ≠ b | Любой, кроме bn | Любой, кроме bn
                    if (!st.HaveAny_A(RC.MinusLocuses(row.Zero, row.First)[0]))
                    {
                        row.DirectFormula = "-";
                        row.DirectResult = 1;
                        row.ReversFormula = "-";
                        row.ReversResult = 1;
                        row.IsMutant = true;
                        return;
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
                    .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
            return;
        }

        #region Helper

        #endregion
    }
}
