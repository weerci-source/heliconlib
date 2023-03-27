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
    /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR) — [1] стр.108
    /// </summary>
    public class CAG : IComputeMethod
    {
        public CAG()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);

            Caption = PluggersRes.r_checked_person_allaged_parent_allaged_granparent;
            Type = RC.TypeOfCompute.r_checked_person_allaged_parent_allaged_granparent;
            Ord = RC.Ord.CAG_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name}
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

                    // Получаем локусы родителя и прародителя 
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
                    Debug.WriteLine("");

                    CAG_LR(row);

                    ct.Add(row);

                }

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }

        public static void CAG_LR(ComputeRow row)
        {
            GC cc = new GC(row.First, row.Second);
            if (RC.IsGM(row.Zero))
            {
                GC caa = new GC(row.Zero, row.Second);
                switch (caa.CompareResult)
                {
                    case CCR.GM_EQUAL:
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        break;
                    case CCR.GM_GT_INTERSECT:
                        // 0,5 + 0,5pa
                        row.DirectFormula = $"0,5 + 0,5 * {ComputeOut.pn(row.Zero[0].Name)}";
                        row.DirectResult = 0.5 + 0.5 * row.Zero[0].Freq;
                        break;
                    default:
                        // pa
                        row.DirectFormula = $"{ComputeOut.pn(row.Zero[0].Name)}";
                        row.DirectResult = row.Zero[0].Freq;
                        break;
                }

                // Revers formula (pa(2 – pa))^2
                row.ReversFormula = ComputeOut.P_GA2(row.Zero[0], out double rres1);
                row.ReversResult = rres1;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);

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
                GC fs = new GC(row.First, row.Second);

                // Если генотипы проверяемого лица и предполагаемого родителя совпадают
                if (zf.Diff.Count == 0)
                {
                    // Если прародитель имеет имеет гомозиготный локус совпадающий с аллелями прародителя или локус совпадающий с ним
                    // ab | ab | aa or ab 
                    if (fs.HaveGM_AorB(row.Zero) || fs.CompareResult == CCR.GT_EQUAL)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        return;
                    }

                    // Если проверяемое лицо и прародитель имеют пересечение
                    // ab | ab | ac or bc
                    if (fs.IsIntersect)
                    {
                        // 0,5 + 0,5pa + 0,5pb
                        row.DirectFormula = $"0,5 + 0,5 * {ComputeOut.pn(row.Zero[0].Name)} + 0,5 * {ComputeOut.pn(row.Zero[1].Name)}";
                        row.DirectResult = 0.5 + 0.5 * row.Zero[0].Freq + 0.5 * row.Zero[1].Freq;
                        return;
                    }

                    // Если проверяемое лицо и прародитель не имеют пересечение
                    // ab | ab | ac or bc
                    if (!fs.IsIntersect)
                    {
                        //pa + pb
                        row.DirectFormula = $"{ComputeOut.pn(row.Zero[0].Name)} + {ComputeOut.pn(row.Zero[1].Name)}";
                        row.DirectResult = row.Zero[0].Freq + row.Zero[1].Freq;
                        return;
                    }

                    return;
                };

                // Если генотипы проверяемого лица и предполагаемого родителя не совпадают
                if(zf.Diff.Count > 0)
                {
                    // Локус содержащийся в проверяемом лице, но не содержащийся в предполагаемом родителе
                    // ab | an => b
                    Allele b = RC.MinusLocuses(row.Zero, row.First)[0];

                    // Если локус прародителя имеет гомозиготный локус совпадающий с b
                    // ab | an | bb
                    if (RC.IsGM_A(row.Second, b))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                        return;
                    };

                    // Если локус прародителя пересекается с b
                    // ab | an | bn, где n ≠ b
                    if (row.Second.Contains(b, new AlleleIdNameComparer()))
                    {
                        // 0,5 + 0,5pb
                        row.DirectFormula = $"0,5 + 0,5 * {ComputeOut.pn(b.Name)}";
                        row.DirectResult = 0.5 + 0.5 * b.Freq;
                        return;
                    };

                    // Если локус прародителя не пересекается с b
                    if (!row.Second.Contains(b, new AlleleIdNameComparer()))
                    {
                        // pb
                        row.DirectFormula = $"{ComputeOut.pn(b.Name)}";
                        row.DirectResult = b.Freq;
                        return;
                    };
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

    }
}
