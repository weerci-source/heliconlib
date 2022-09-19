using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using MegaC.Reports;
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
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.profile_name;
            _P.Hide(new ComputeFields[] { ComputeFields.First, ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.profile_name;
            _LR[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            _LR.Hide(new ComputeFields[] { ComputeFields.First, ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            _PP = new Fields();
            _PP[ComputeFields.Zero].Caption = PluggersRes.profile_name;
            _PP.Hide(new ComputeFields[] { ComputeFields.First, ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR, ComputeOptionType.PP }, true);

            Caption = Common.Res.ProfileWindow_DirectIdentification;
            Type = BlendCommon.Type.r_direct;
            Ord = BlendCommon.Ord.DIR_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.profile_name},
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
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(1).Select(n => new Profile(n.Profile)).ToList();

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

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf)
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты: " + row.Zero.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));

                    switch (ComputeCommon.SelectedOptionsType(this))
                    {
                        case ComputeOptionType.LR:
                            DIR_LR(row);
                            break;
                        case ComputeOptionType.PP:
                            DIR_PP(row);
                            break;
                        default:
                            DIR_P(row);
                            break;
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

        public static void DIR_P(ComputeRow row)
        {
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
        }

        public static void DIR_LR(ComputeRow row)
        {
            row.DirectFormula = "1";
            row.DirectResult = 1;
            /*  N   |   Ребенок |  Формула 
                1   |   aa      |   pa*pa     
                2   |   ab      |  2*pa*pb
            */
            if (row.Zero.Count() == 1) // Гомозиготный локус
            {
                row.ReversFormula = ComputeOut.P_GM(row.Zero.ElementAt(0), out double res);
                row.ReversResult = res;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0] }, lc.OutFormat.Rtf);
            }
            else // Гетерозиготный локус
            {
                row.ReversFormula = ComputeOut.P_GT(row.Zero.ElementAt(0), row.Zero.ElementAt(1), out double res);
                row.ReversResult = res;
                row.Freq = ComputeOut.Freq(new List<Allele> { row.Zero[0], row.Zero[1] }, lc.OutFormat.Rtf);
            }
        }

        public static void DIR_PP(ComputeRow row)
        {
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
                    }
                    break;
                case ComputeOptionType.PP:
                    {
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"\prod {}_{i=1}^nQ_i" },
                            DirectResult = ct.Direct,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = "(произведение частот)"
                        });
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"LR=1/\prod {}_{i=1}^nQ_i" },
                            DirectResult = ct.InvertDirect,
                            IsTotal = true,
                            obj1 = "Last",
                        });
                        ct.Add(new ComputeRow
                        {
                            Locus = new Locus { Name = @"PP=[1/(1+\prod {}_{i=1}^nQ_1)] \times100 \%" },
                            DirectResult = ct.Probability,
                            IsTotal = true,
                            obj1 = "Last",
                            obj2 = "(вероятность идентичности, %)",
                            obj3 = "Third"
                        });
                    }
                    break;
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
                    }
                    break;
            }


        }

        public override void Report(ComputeTable ct)
        {
            string text = Fb.Dictionary.LoadReportTemplate(Type);

            switch (ComputeCommon.SelectedOptionsType(this))
            {
                case ComputeOptionType.LR:
                    new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_d_lr)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
                    break;
                case ComputeOptionType.PP:
                    string res = Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_d_pp);
                    //new ReportToExcel().Upload(null, );
                    break;
                default:
                    new ReportToWord().Upload(text?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                    .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile.Name));
                    break;
            }


        }


    }

}
