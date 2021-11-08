using LiteGL.CommonSet;
using LiteGL.Compute;
using lc = LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;

namespace Blend
{
    /// <summary>
    /// Смесь 3-х лиц: 3 предполагаемых лица
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class ThreeAlleged : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "0111";

        public NC CodeNC => NC.blend_sss;

        public bool IsBlend => true;

        public ComputeType Type => ComputeType.b_alleged_alleged_alleged;

        public string Caption => PluggersRes.b_method_3_alleged;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
        };

        public ObservableCollection<ComputeOptions> Options { get; } = new ObservableCollection<ComputeOptions>
        {
            new ComputeOptions { Type = ComputeOptionType.p, Value = true}
        };

        public int Count => Profiles.Count;

        public double Ord => 3;

        public void Compute(ComputeTable ct)
        {
            ct.Clear();

            if (ct.Reason != string.Empty)
                return;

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

                    ct.Add(new ComputeRows(ct)
                    {
                        Direct = new ComputeRow
                        {
                            Locus = item,
                            BlendAllelies = item.Allelies,
                            FirstAllelies = l1.Allelies,
                            SecondAllelies = l2.Allelies,
                            ThirdAllelies = l3.Allelies,
                            FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf),
                            ResultFormula = UniBlend.Calc(item.Allelies, item.Allelies, 3)
                        }
                    });

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);
                }

                ct.Add(new ComputeRows(ct)
                {
                    obj1 = "Last",
                    obj2 = "First"
                });

                ct.Add(new ComputeRows(ct)
                {
                    obj1 = "Last",
                    obj2 = "Second"
                });


            }
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }

        }

        public string FieldCaption(string field)
        {

            Fields.Caption.TryGetValue(field, out string str);
            return str;
        }

        public bool IsEnabled(string field)
        {
            return true;
        }

        public Visibility IsVisible(string field)
        {
            switch (field)
            {
                case "Locus":
                case "Zero":
                case "First":
                case "Second":
                case "Third":
                case "Freq":
                case "Formula":
                case "Result":
                case "P":
                    return Visibility.Visible;
                default:
                    return Visibility.Collapsed;
            }
        }

    }
}
