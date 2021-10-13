using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Blend
{
    /// <summary>
    /// Смесь 3-х лиц: 2 предполагаемых + 1 неизвестное
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class TwoAllegedUnknown : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "0113";

        public NC CodeNC => NC.blend_ssu;

        public bool IsBlend => true;

        public ComputeType Type => ComputeType.b_alleged_alleged_unknown;

        public string Caption => PluggersRes.b_method_2_alleged_unknown;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = PluggersRes.blend_unknown_person, IsUnknown = true}
        };

        public ObservableCollection<ComputeOptions> Options { get; } = new ObservableCollection<ComputeOptions>
        {
            new ComputeOptions { Type = ComputeOptionType.p, Value = true},
            new ComputeOptions { Type = ComputeOptionType.lr, Value = true}
        };

        public int Count => Profiles.Count;

        public double Ord => 6;

        public void Compute(ComputeTable ct)
        {
            ct.Clear();

            if (ct.Reason != string.Empty)
                return;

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

                    // Расчет ведется только по общим локусам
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

                    ComputeRows cr = new ComputeRows(ct)
                    {
                        Direct = new ComputeRow
                        {
                            Locus = item,
                            BlendAllelies = item.Allelies,
                            FirstAllelies = l1.Allelies,
                            SecondAllelies = l2.Allelies,
                            FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), OutFormat.Rtf)
                        },
                        Reverse = new ComputeRow
                        {
                            Locus = item,
                            BlendAllelies = item.Allelies,
                            FirstAllelies = l1.Allelies,
                            SecondAllelies = l2.Allelies,
                            FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), OutFormat.Rtf)
                        }
                    };

                    UniCalc.c_known_alleged_unknown(cr.Direct);
                    cr.Reverse.ResultFormula = UniBlend.Calc(cr.Reverse.BlendAllelies, cr.Reverse.BlendAllelies, 3);
                    ct.Add(cr);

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
            switch (field)
            {
                case "Third":
                    return PluggersRes.blend_unknown_person;
                case "Formula":
                    return Common.Res.CompareWindow_DirectF;
                case "Result":
                    return Common.Res.CompareWindow_ResultD_1;
                default:
                    Fields.Caption.TryGetValue(field, out string str);
                    return str;
            }
        }

        public bool IsEnabled(string field)
        {
            switch (field)
            {
                case "Third":
                    return false;
                default:
                    return true;
            }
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
                case "ReversFormula":
                case "Revers":
                case "LR":
                case "P":
                    return Visibility.Visible;
                default:
                    return Visibility.Collapsed;
            }
        }
    }
}
