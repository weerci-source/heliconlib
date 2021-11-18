using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using lc = LiteGL.Compute;

namespace Blend
{
    /// <summary>
    /// Смесь 2-х лиц (1 предполагаемое + 1 неизвестное)
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class AllagedUnknown : BaseNotify, IComputeMethod
    {
        public AllagedUnknown()
        {

            _Fields = new Fields();
            _Fields[ComputeFields.First].Caption = PluggersRes.blend_allaged_person;
            _Fields[ComputeFields.Second].Caption = PluggersRes.blend_unknown_person;
            _Fields[ComputeFields.Second].Enabled = false;
            _Fields[ComputeFields.Second].Width = 0;
            _Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.PP, ComputeFields.P });

            _Options = new Options();
            _Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP, ComputeOptionType.P }, false);
        }

        private readonly Fields _Fields;
        private readonly Options _Options;

        public string Caption => PluggersRes.b_method_alleged_unknown;

        public ComputeType Type => ComputeType.b_alleged_unknown;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_unknown_person, IsUnknown = true},
        };

        public Options Options => _Options;

        public Fields Fields => _Fields;
       
        public double Ord => BlendCommon.AU_ORD;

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

                    // Расчет ведется только по общим локсам
                    if (l1 == null)
                        continue;

                    // Генотип предполагаемого лица должен входить в генотип смеси
                    IEnumerable<string> a_item = item.Allelies.Select(n => n.Name);
                    IEnumerable<string> a1 = l1.Allelies.Select(n => n.Name);
                    if (a1.Except(a_item).Count() > 0)
                    {
                        ct.Reason = Common.Res.BlendWindow_Reason5;
                        return;
                    }

                    // Отмечаются общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies });

                    ComputeRow cr = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies,
                        First = l1.Allelies,
                        Second = item.Allelies.Except(l1.Allelies, new AlleleIdNameComparer()),
                        Freq = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf)
                    };

                    ResultFormula res;
                    res = UniCalc.c_known_alleged(cr);
                    cr.DirectFormula = res.Formula;
                    cr.DirectResult = res.Result;

                    res = UniBlend.Calc(item.Allelies, item.Allelies, 2);
                    cr.ReversResult = res.Result;
                    cr.ReversFormula = res.Formula;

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
