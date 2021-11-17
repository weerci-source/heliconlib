using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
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
    public class KnownAllegedUnknown : BaseNotify, IComputeMethod
    {

        public KnownAllegedUnknown()
        {
            _Fields = new Fields();
            _Fields[ComputeFields.First].Caption = PluggersRes.blend_known_person;
            _Fields[ComputeFields.Second].Caption = PluggersRes.blend_allaged_person;
            _Fields[ComputeFields.Third].Caption = PluggersRes.blend_unknown_person;
            _Fields[ComputeFields.Third].Enabled = false;
            _Fields[ComputeFields.Third].Width = 0;
            _Fields.Hide(new ComputeFields[] { ComputeFields.Fourth, ComputeFields.PP, ComputeFields.P });

            _Options = new Options();
            _Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP, ComputeOptionType.P }, false);
        }

        private readonly Fields _Fields;
        private readonly Options _Options;

        public string Caption => PluggersRes.b_method_known_alleged_unknown;

        public ComputeType Type => ComputeType.b_known_alleged_unknown;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_known_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_unknown_person, IsUnknown = true}
        };

        public Options Options => _Options;

        public Fields Fields => _Fields;

        public double Ord => BlendCommon.KAU_ORD;

        public void Compute(ComputeTable ct)
        {
            // Проверка возможности проведения расчета
            if ((ct.Reason = ComputeCommon.CheckBlendReason(this)) != string.Empty)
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
                        ct.Reason = Common.Res.BlendWindow_Reason5;
                        return;
                    }

                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies, l2.Allelies });

                    ComputeRow cr = new ComputeRow
                    {

                        Locus = item,
                        Zero = item.Allelies,
                        First = l1.Allelies,
                        Second = l2.Allelies,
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
                ct.Reason = e.Message;
            }
        }        
    }
}
