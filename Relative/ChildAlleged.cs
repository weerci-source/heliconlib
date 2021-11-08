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

namespace Relative
{
    /// <summary>
    /// Метод расчета: ребенок и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class ChildAlleged : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "101";

        public NC CodeNC => NC.cognition_s;

        public bool IsBlend => false;

        public ComputeType Type => ComputeType.r_child_alleged;

        public string Caption => Common.Res.CognationPresenter_MethodOneParent;

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.r_child},
            new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name}
        };

        public ObservableCollection<ComputeOptions> Options { get; } = new ObservableCollection<ComputeOptions>
        {
            new ComputeOptions { Type = ComputeOptionType.p, Value = true},
            new ComputeOptions { Type = ComputeOptionType.lr, Value = false}
        };

        public int Count => Profiles.Count();

        public double Ord => RelativeCommon.CA_ORD;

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

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies });

                    ComputeRow directRow = new ComputeRow
                    {
                        Locus = item,
                        BlendAllelies = item.Allelies,
                        FirstAllelies = l1.Allelies,
                        FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf),
                    };

                    ComputeRow reverseRow = new ComputeRow
                    {
                        Locus = item,
                        BlendAllelies = item.Allelies,
                        FirstAllelies = l1.Allelies,
                        FreqAllelies = ComputeOut.Freq(item.Allelies.ToArray(), lc.OutFormat.Rtf),
                    };

                    /*  N   |   Ребенок(C)  |   Родитель(R) |   Формула прямая    |   Формула обратная
                        1   |   aa          |   aa(ab)      |   pa*(2 – pa)       |   (pa*(2 – pa))^2
                        2   |   ab          |   ab          | (pa+pb)*(2-(pa+pb)) |   2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
                    */
                    double pa = item.Allelies[0].Freq;
                    double pb = item.Allelies.Count > 1 ? item.Allelies[1].Freq : 1;
                    if (item.Allelies.Count == 1) // Гомозиготный локус - все аллели от известного лица
                    {
                        directRow.ResultFormula = new ResultFormula
                        {
                            Result = pa * (2 - pa),
                            Formula = ComputeOut.CAP(item.Allelies[0], null, lc.OutFormat.Rtf)
                        };
                        reverseRow.ResultFormula = new ResultFormula
                        {
                            Result = Math.Pow(pa * (2 - pa), 2),
                            Formula = ComputeOut.CAP_R(item.Allelies[0], null),
                        };
                    }
                    else // Локус гетерозиготный
                    {
                        directRow.ResultFormula = new ResultFormula
                        {
                            Result = (pa + pb) * (2 - (pa + pb)),
                            Formula = ComputeOut.CAP(item.Allelies[0], item.Allelies[1], lc.OutFormat.Rtf)
                        };
                        reverseRow.ResultFormula = new ResultFormula
                        {
                            Result = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb),
                            Formula = ComputeOut.CAP_R(item.Allelies[0], item.Allelies[1]),
                        };
                    }

                    ct.Add(new ComputeRows(ct)
                    {
                        Direct = directRow,
                        Reverse = reverseRow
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

            switch (field)
            {
                case "Zero":
                    return PluggersRes.r_child;
                case "First":
                    return PluggersRes.r_alleged_parent_name;
                default:
                    Fields.Caption.TryGetValue(field, out string str);
                    return str;
            }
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
                case "Freq":
                case "Formula":
                case "Result":
                case "P":
                    return Visibility.Visible;
                case "LR":
                    ComputeOptions res = Options.FirstOrDefault(n => n.Type == ComputeOptionType.lr);
                    if (res == null)
                        return Visibility.Collapsed;

                    return res.Value ? Visibility.Visible : Visibility.Collapsed;
                default:
                    return Visibility.Collapsed;
            }
        }
    }
}
