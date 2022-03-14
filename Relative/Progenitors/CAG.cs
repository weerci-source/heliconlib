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
            Type = RelativeCommon.TypeOfCompute.r_checked_person_allaged_parent_allaged_granparent;
            Ord = RelativeCommon.Ord.CAG_ORD;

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
                        Second = l2.Allelies.AlleleOrder()
                    };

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
            GenotypeComparer cc = new GenotypeComparer(row.First, row.Second);
            if (Locus.IsGM(row.Zero))
            {
                GenotypeComparer caa = new GenotypeComparer(row.Zero, row.Second);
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
                Allele a = row.First[0];
                Allele b = row.First[1];

                // Если генотипы родителя и ребенка совпадают ab | ab
                if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First }))
                {
                    if (Locus.DiffAllelies(row.Zero.Concat(row.First), row.Second).Count() == 0 ||
                        cc.HaveGM_A(row.Zero[0]))
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                    }
                    else if (Locus.CommonAllelies(row.First, row.Second).Count() > 0) // Есть общие аллели
                    {
                        // 0,5 + 0,5pa + 0,5pb
                        row.DirectFormula = $"0,5 + 0,5 * {ComputeOut.pn(a.Name)} + 0,5 * {ComputeOut.pn(b.Name)}";
                        row.DirectResult = 0.5 + 0.5 * a.Freq + 0.5 * b.Freq;
                    }
                    else
                    {
                        //pa + pb
                        row.DirectFormula = $"{ComputeOut.pn(a.Name)} + {ComputeOut.pn(b.Name)}";
                        row.DirectResult = a.Freq + b.Freq;
                    }
                }
                else // Если локус ребенка не совпадает с локусом родителя ab | an
                {
                    if (Locus.IsGM(row.Second) && Locus.CommonAllelies(row.Zero, row.Second)[0].Id == row.Second[0].Id)
                    {
                        row.DirectFormula = $"1";
                        row.DirectResult = 1;
                    }
                    else if (!Locus.IsGM(row.Second) && Locus.CommonAllelies(row.Zero, row.Second).Count() > 0)
                    {
                        // 0,5 + 0,5pb
                        row.DirectFormula = $"0,5 + 0,5 * {ComputeOut.pn(b.Name)}";
                        row.DirectResult = 0.5 + 0.5 * b.Freq;
                    }
                    else
                    {
                        // pb
                        row.DirectFormula = $"{ComputeOut.pn(b.Name)}";
                        row.DirectResult = b.Freq;
                    }
                }

                // Revers formula 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                string ff1 = ComputeOut.P_GA(row.Zero[0], out double rres1);
                string ff2 = ComputeOut.P_GA(row.Zero[1], out double rres2);
                string ff3 = ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double rres3);
                row.ReversFormula = $"2 * {ff1} * {ff2} - {ff3} * {ff3}";
                row.ReversResult = 2 * rres1 * rres2 - rres3 * rres3;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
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

    }
}
