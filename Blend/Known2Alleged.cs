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

namespace Blend
{
    /// <summary>
    /// Смесь 3-х лиц: 1 известное + 2 предполагаемых
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class Known2Alleged : BaseNotify, IComputeMethod
    {
        
        public Known2Alleged()
        {
            _Fields = new Fields();
            _Fields[ComputeFields.First].Caption = PluggersRes.blend_known_person;
            _Fields[ComputeFields.Second].Caption = PluggersRes.blend_allaged_person;
            _Fields[ComputeFields.Third].Caption = PluggersRes.blend_allaged_person;
            _Fields.Hide(new ComputeFields[] {
                ComputeFields.Fourth,
                ComputeFields.PP, ComputeFields.LR, ComputeFields.Revers, ComputeFields.ReversFormula
            });

            _Options = new Options();
            _Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP, ComputeOptionType.LR }, false);
        }

        private readonly Fields _Fields;
        private readonly Options _Options;

        public string Caption => PluggersRes.b_method_known_2_alleged;

        public ComputeType Type => ComputeType.b_known_alleged_alleged;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_known_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
        };

        public Options Options => _Options;

        public Fields Fields => _Fields;

        public double Ord => BlendCommon.KAA_ORD;

        public void Compute(ComputeTable ct)
        {
            // Проверка возможности проведения расчета
            if ((ct.Reason = ComputeCommon.CheckBlendReason(this)) != string.Empty)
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
                        ct.Reason = Common.Res.BlendWindow_Reason4;
                        return;
                    }

                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies, l2.Allelies, l3.Allelies });

                    ComputeRow cr = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies,
                        First = l1.Allelies,
                        Second = l2.Allelies,
                        Third = l3.Allelies,
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf),
                    };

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

                    cr.DirectResult = res.Result;
                    cr.DirectFormula = res.Formula;

                    ct.Add(cr);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);

                }

                ct.Add(new ComputeRow
                {
                    Locus = new Locus { Name = Common.Res.CompareWindow_Total },
                    DirectResult = ct.Direct,
                    IsTotal = true,
                    obj1 = "Last",
                });
                ct.Add(new ComputeRow
                {
                    Locus = new Locus { Name = Common.Res.CompareWindow_ResultLR_1 },
                    DirectResult = ct.InvertDirect,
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


