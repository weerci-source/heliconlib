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

namespace Blend
{
    /// <summary>
    /// Метод расчета - прямая идентификация (вероятность случайного совпадения)
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class Direct : IComputeMethod
    {
        public Direct()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.profile_name;
            Fields[ComputeFields.First].Caption = PluggersRes.profile_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.profile_name;
            Fields[ComputeFields.Third].Caption = PluggersRes.profile_name;
            Fields[ComputeFields.Fourth].Caption = PluggersRes.profile_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Revers, ComputeFields.ReversFormula });
            Fields.UnEnabled(new ComputeFields[] { ComputeFields.First, ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);
            Caption = Common.Res.ProfileWindow_DirectIdentification;
            Type = BlendCommon.Type.r_direct;
            Ord = BlendCommon.Ord.DIR_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.profile_name},
                new ComputeProfile{ Caption = PluggersRes.profile_name},
                new ComputeProfile{ Caption = PluggersRes.profile_name},
                new ComputeProfile{ Caption = PluggersRes.profile_name},
                new ComputeProfile{ Caption = PluggersRes.profile_name},
            };

            Profiles[1].SetValue(WpfExtensions.IsCalcProfileProperty, false);
            Profiles[2].SetValue(WpfExtensions.IsCalcProfileProperty, false);
            Profiles[3].SetValue(WpfExtensions.IsCalcProfileProperty, false);
            Profiles[4].SetValue(WpfExtensions.IsCalcProfileProperty, false);
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(1).Select(n => new Profile(n.Profile)).ToList();

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                // Проверка возможности проведения расчета
                if ((ct.Reason = new List<string> { ComputeCommon.CheckRelativeReason(profiles, this) }).Count() != 0)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf)
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты: " + row.Zero.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));

                    /*  N   |   Ребенок |  Формула 
                        1   |   aa      |   pa*pa     
                        2   |   ab      |  2*pa*pb
                    */
                    if (row.Zero.Count() == 1) // Гомозиготный локус
                    {
                        row.DirectFormula = ComputeOut.P_GM(row.Zero.ElementAt(0), out double res);
                        row.DirectResult = res;
                    }
                    else // Гетерозиготный локус
                    {
                        row.DirectFormula = ComputeOut.P_GT(row.Zero.ElementAt(0), row.Zero.ElementAt(1), out double res);
                        row.DirectResult = res;
                    }

                    Debug.WriteLine($"Direct result: {row.DirectResult:E3}");
                    Debug.WriteLine($"Total result: {ct.Direct:E3}");
                    Debug.WriteLine($"1/direct: {ct.InvertDirect:E3}");
                    Debug.WriteLine("");

                    ct.Add(row);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);

                }

                AddLastRow(ct);

            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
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
            string text = Fb.Dictionary.LoadReportTemplate(Type);

            new ReportToWord().Upload(text?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile.Name));
        }

        
    }

}
