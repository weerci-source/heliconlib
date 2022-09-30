using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using lc = LiteGL.Compute;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using LiteGL.Converters;
using LiteGL.Reports;
using LiteGL.Data;

namespace Blend
{
    /// <summary>
    /// Смесь 3-х лиц: 1 известное + 2 предполагаемых
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class KAA : IComputeMethod
    {

        public KAA()
        {
            _P = new Fields();
            _P[ComputeFields.First].Caption = PluggersRes.blend_known_person;
            _P[ComputeFields.Second].Caption = PluggersRes.blend_allaged_person;
            _P[ComputeFields.Third].Caption = PluggersRes.blend_allaged_person;
            _P.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.PP, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.First].Caption = PluggersRes.blend_known_person;
            _LR[ComputeFields.Second].Caption = PluggersRes.blend_allaged_person;
            _LR[ComputeFields.Third].Caption = PluggersRes.blend_allaged_person;
            _LR.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.PP });


            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR }, true);

            Caption = PluggersRes.b_method_known_2_alleged;
            Type = BlendCommon.Type.b_known_alleged_alleged;
            Ord = BlendCommon.Ord.KAA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.blend_persons},
                new ComputeProfile{ Caption = PluggersRes.blend_known_person},
                new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
                new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            };
        }


        private readonly Fields _P;
        private readonly Fields _LR;

        public override Fields Fields
        {
            get
            {
                switch (ComputeCommon.SelectedOptionsType(this))
                {
                    case ComputeOptionType.LR:
                        return _LR;
                    default:
                        return _P;
                }
            }
        }

        public override void Compute(ComputeTable ct)
        {
            // Проверка возможности проведения расчета
            if ((ct.Reason = ComputeCommon.CheckBlendReason(this)).Count() != 0)
                return;

            ct.Clear();

            try
            {
                // Копирование профилей
                IEnumerable<Profile> profiles = Profiles.Select(n => new Profile(n.Profile));

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());


                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по смеси*/)
                {
                    // Удаление не расчетных локусов
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локсам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    // Генотипы лиц должны составлять генотип смеси
                    IEnumerable<string> a_item = item.Allelies.Select(n => n.Name);
                    IEnumerable<string> a1 = l1.Allelies.Select(n => n.Name);
                    IEnumerable<string> a2 = l2.Allelies.Select(n => n.Name);
                    IEnumerable<string> a3 = l3.Allelies.Select(n => n.Name);
                    if (!a_item.OrderBy(n => n).SequenceEqual(a1.Union(a2).Union(a3).OrderBy(n => n)))
                    {
                        ct.Reason = new List<string> { Common.Res.BlendWindow_Reason4 };
                        return;
                    }

                    ComputeCommon.SetIsMatchedProperty(new List<List<Allele>> { item.Allelies.ToList(), l1.Allelies.ToList(),
                        l2.Allelies.ToList(), l3.Allelies.ToList() });

                    ComputeRow cr = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf),
                    };

                    ResultFormula res = GetKAA_P(item, cr);

                    switch (ComputeCommon.SelectedOptionsType(this))
                    {
                        case ComputeOptionType.LR:
                            cr.DirectFormula = "1";
                            cr.DirectResult = 1;

                            cr.ReversFormula = res.Formula;
                            cr.ReversResult = res.Result;

                            break;
                        default:
                            cr.DirectResult = res.Result;
                            cr.DirectFormula = res.Formula;

                            break;
                    };


                    ct.Add(cr);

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

        private static ResultFormula GetKAA_P(Locus item, ComputeRow cr)
        {
            ResultFormula res;
            switch (item.Allelies.Count)
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    res = UniBlend.Calc(null, cr.Zero, 2);
                    break;
                case 2:
                    {
                        var u = item.Allelies.Except(cr.First, new AlleleIdNameComparer());
                        if (u.Count() == 0)
                        {
                            res = UniBlend.Calc(null, cr.Zero, 2);
                        }
                        else
                            res = UniBlend.Calc(u, cr.Zero, 2);
                        break;
                    }
                default:
                    {
                        var u = item.Allelies.Except(cr.First, new AlleleIdNameComparer());
                        res = UniBlend.Calc(u, cr.Zero, 2);
                        break;
                    }
            }

            return res;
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
                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_blend_kaa_p)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableBlend(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(ct.InvertDirect))
                    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[2]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[3]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[1]?.Profile?.Name)
                    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name));
            }
            else
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_blend_kaa_lr)?
                       .Replace(ReportToWord.D_TAB, ComputeReports.getTableBlend(ct, this))
                       .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                       .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(ct.InvertDirect))
                       .Replace(ReportToWord.D_PROFILE_1, this.Profiles[2]?.Profile?.Name)
                       .Replace(ReportToWord.D_PROFILE_2, this.Profiles[3]?.Profile?.Name)
                       .Replace(ReportToWord.D_PROFILE_3, this.Profiles[1]?.Profile?.Name)
                       .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name));
            }



        }
    }
}


