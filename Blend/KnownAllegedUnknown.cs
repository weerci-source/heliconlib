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
using System.Linq;
using System.Windows;
using lc = LiteGL.Compute;

namespace Blend
{
    /// <summary>
    /// Смесь 3-х лиц: 1 известное + 1 предполагаемое + 1 неизвестное
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class KnownAllegedUnknown : IComputeMethod
    {

        public KnownAllegedUnknown()
        {
            Fields[ComputeFields.First].Caption = PluggersRes.blend_known_person;
            Fields[ComputeFields.Second].Caption = PluggersRes.blend_allaged_person;
            Fields[ComputeFields.Third].Caption = PluggersRes.blend_unknown_person;
            Fields[ComputeFields.Third].Enabled = false;
            Fields[ComputeFields.Third].Width = 0;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.PP, ComputeFields.P });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);
            Caption = PluggersRes.b_method_known_alleged_unknown;
            Type = BlendCommon.Type.b_known_alleged_unknown;
            Ord = BlendCommon.Ord.KAU_ORD;
            ComputeCommon.SetOptions(this, ComputeOptionType.LR);

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.blend_persons},
                new ComputeProfile{ Caption = PluggersRes.blend_known_person},
                new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
                new ComputeProfile{ Caption = PluggersRes.blend_unknown_person, IsUnknown = true}
            };

        }

        public override void Compute(ComputeTable ct)
        {
            // Проверка возможности проведения расчета
            if ((ct.Reason = new List<string> { ComputeCommon.CheckBlendReason(this) }).Count() != 0)
                return;

            ct.Clear();

            try
            {
                // Копирование профилей
                IEnumerable<Profile> profiles = Profiles.Where(n => n.Profile != null).Select(n => new Profile(n.Profile));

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

                    // Расчет ведется только по общим локсам
                    if (l1 == null || l2 == null)
                        continue;

                    // Генотип предполагаемых лиц должен входить в генотип смеси
                    IEnumerable<string> a_item = item.Allelies.Select(n => n.Name);
                    IEnumerable<string> a1 = l1.Allelies.Select(n => n.Name);
                    IEnumerable<string> a2 = l2.Allelies.Select(n => n.Name);
                    if (a1.Except(a_item).Count() > 0 || a2.Except(a_item).Count() > 0)
                    {
                        ct.Reason = new List<string> { Common.Res.BlendWindow_Reason5 };
                        return;
                    }

                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies, l2.Allelies });

                    ComputeRow cr = new ComputeRow
                    {

                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf)

                    };

                    ResultFormula res = UniCalc.c_known_alleged_unknown(cr);
                    cr.DirectFormula = res.Formula;
                    cr.DirectResult = res.Result;

                    res = UniCalc.c_known_alleged_alleged(cr);
                    cr.ReversFormula = res.Formula;
                    cr.ReversResult = res.Result;

                    ct.Add(cr);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);
                }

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
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }
        }
        public override void Report(ComputeTable ct)
        {
            string text = Fb.Dictionary.LoadReportTemplate(Type);

            new ReportToWord().Upload(text
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableBlend(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                .Replace(ReportToWord.D_KNOWN, this.Profiles[1]?.Profile?.Name)
                .Replace(ReportToWord.D_P1, this.Profiles[2]?.Profile?.Name)
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR))
            );
        }
    }
}
