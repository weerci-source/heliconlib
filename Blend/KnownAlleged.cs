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

namespace Blend
{
    /// <summary>
    /// Смесь 2-х лиц (1 известное + 1 предполагаемое) 
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class KnownAlleged : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "021";

        public bool IsBlend => true;

        public bool IsLR => false;

        public ComputeType Type => ComputeType.b_known_alleged;

        private string _Caption = Common.Res.BlendWindow_Method2;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_known_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person}
        };

        public int Count => Profiles.Count;

        public double Ord { get; set; } = 20;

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

                    // Расчет ведется только по общим локсам
                    if (l1 == null || l2 == null)
                        continue;

                    // Генотипы лиц должны составлять генотип смеси
                    IEnumerable<string> a_item = item.Allelies.Select(n => n.Name);
                    IEnumerable<string> a1 = l1.Allelies.Select(n => n.Name);
                    IEnumerable<string> a2 = l2.Allelies.Select(n => n.Name);
                    if (!a_item.OrderBy(n => n).SequenceEqual(a1.Union(a2).OrderBy(n => n)))
                    {
                        ct.Reason = Common.Res.BlendWindow_Reason4;
                        return;
                    };

                    ComputeRow cr = new ComputeRow
                    {
                        Locus = item,
                        BlendAllelies = item.Allelies,
                        FirstAllelies = l1.Allelies,
                        SecondAllelies = l2.Allelies,
                        FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), OutFormat.Rtf),
                    };

                    if (item.Allelies.Count == 1)// Гомозиготный локус, все аллели от известного лица
                        cr.ResultFormula = UniBlend.Calc(null, item.Allelies, 1);
                    else
                    {
                        // Аллели извесного лица совпадают с аллелями смеси - все аллели от известного лица
                        var u = item.Allelies.Except(l1.Allelies, new AlleleIdNameComparer()); ;
                        if (u.Count() == 0)
                            cr.ResultFormula = UniBlend.Calc(null, item.Allelies, 1);
                        else
                            cr.ResultFormula = UniBlend.Calc(u, item.Allelies, 1);
                    }

                    ct.Add(new ComputeRows
                    {
                        Direct = cr
                    });

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);
                }

                ct.Add(new ComputeRows
                {
                    Direct = new ComputeRow
                    {
                        OutFormat = "Direct",
                        ResultFormula = new ResultFormula { Result = 1 }
                    }
                });

                ct.Add(new ComputeRows
                {
                    Direct = new ComputeRow
                    {
                        OutFormat = "InvertDirect",
                        ResultFormula = new ResultFormula { Result = 1 }
                    }
                });


            }
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }
        }
    }
}
