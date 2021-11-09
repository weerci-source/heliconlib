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

namespace Relative
{
    /// <summary>
    /// Метод расчета: ребенок и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class ChildAlleged : BaseNotify, IComputeMethod
    {
        public string Caption => Common.Res.CognationPresenter_MethodOneParent;

        public ComputeType Type => ComputeType.r_child_alleged;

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

        public ObservableCollection<ComputeFields> Fields
        {
            get
            {
                ComputeOptionType opt = ComputeCommon.SelectedOptions(this);
                switch (opt)
                {
                    case ComputeOptionType.lr:
                        return new ObservableCollection<ComputeFields>{
                            ComputeFields.Locus, ComputeFields.Zero, ComputeFields.First, ComputeFields.Freq, ComputeFields.Formula, ComputeFields.Result,
                            ComputeFields.ReversFormula, ComputeFields.Revers, ComputeFields.LR, ComputeFields.P
                        };
                    default:
                        return new ObservableCollection<ComputeFields>{
                            ComputeFields.Locus, ComputeFields.Zero, ComputeFields.First, ComputeFields.Freq, ComputeFields.Formula, ComputeFields.Result, ComputeFields.P
                        };
                }
            }
        }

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

                    // Получаем локус предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies });

                    ComputeRow directRow = new ComputeRow
                    {
                        Locus = item,
                        BlendAllelies = item.Allelies,
                        FirstAllelies = l1.Allelies,
                    };

                    if (ComputeCommon.SelectedOptions(this) == ComputeOptionType.p)
                    {
                        calc_P(directRow);
                        ct.Add(new ComputeRows(ct)
                        {
                            Direct = directRow
                        });
                    }
                    else
                    {
                        ComputeRow reverseRow = new ComputeRow
                        {
                            Locus = item,
                            BlendAllelies = item.Allelies,
                            FirstAllelies = l1.Allelies,
                        };

                        calc_R(directRow, reverseRow);
                        ct.Add(new ComputeRows(ct)
                        {
                            Direct = directRow,
                            Reverse = reverseRow
                        });
                    }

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
        private void calc_P(ComputeRow directRow)
        {
            /*  
               N   |   Ребенок(C)  |   Родитель(R) |   Формула 
               1   |   aa          |   an          |   pa*(2 – pa)       
               2   |   ab          |   an или bn   | (pa+pb)*(2-(pa+pb)) 
            */
            double pa = directRow.BlendAllelies.ElementAt(0).Freq;
            double pb = directRow.BlendAllelies.Count() > 1 ? directRow.BlendAllelies.ElementAt(1).Freq : 1;

            if (directRow.BlendAllelies.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {

                directRow.ResultFormula = new ResultFormula
                {
                    Result = pa * (2 - pa),
                    Formula = ComputeOut.CAP(directRow.BlendAllelies.ElementAt(0), null, lc.OutFormat.Rtf)
                };
                directRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                directRow.ResultFormula = new ResultFormula
                {
                    Result = (pa + pb) * (2 - (pa + pb)),
                    Formula = ComputeOut.CAP(directRow.BlendAllelies.ElementAt(0), directRow.BlendAllelies.ElementAt(1), lc.OutFormat.Rtf)
                };
                directRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.ToArray(), lc.OutFormat.Rtf);
            }
        }


        private void calc_R(ComputeRow directRow, ComputeRow reverseRow)
        {
            /*  Методичка стр. 57.
             *  Две гипотезы:
             *  1. Родителями являются предполагаемый родитель и неизвестное лицо
             *  2. Родителями являются два неизвестных лица
                
                aa  | an    | pa(2 – pa)                    | (pa(2 – pa))^2
                ab  | an    | pb(2 – pb)                    | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                ab  | ab    | (pa + pb) × (2 – (pa + pb))   | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb

            */
            double pa = directRow.BlendAllelies.ElementAt(0).Freq;
            double pb = directRow.BlendAllelies.Count() > 1 ? directRow.BlendAllelies.ElementAt(1).Freq : 1;

            if (directRow.BlendAllelies.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {

                directRow.ResultFormula = new ResultFormula
                {
                    Result = pa * (2 - pa),
                    Formula = ComputeOut.CAP(directRow.BlendAllelies.ElementAt(0), null, lc.OutFormat.Rtf)
                };
                directRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.Take(1).ToArray(), lc.OutFormat.Rtf);
                reverseRow.ResultFormula = new ResultFormula
                {
                    Result = Math.Pow(pa * (2 - pa), 2),
                    Formula = ComputeOut.CAP_R(directRow.BlendAllelies.ElementAt(0), null),
                };
                reverseRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                if (directRow.BlendAllelies.Except(directRow.FirstAllelies, new AlleleNameComparer()).Count() == 0)
                {
                    // Гетерозиготные  аллели у родителя и ребенка совпадают
                    directRow.ResultFormula = new ResultFormula
                    {
                        Result = (pa + pb) * (2 - (pa + pb)),
                        Formula = ComputeOut.CAP(directRow.BlendAllelies.ElementAt(0), directRow.BlendAllelies.ElementAt(1), lc.OutFormat.Rtf)
                    };
                    directRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.ToArray(), lc.OutFormat.Rtf);
                }
                else
                {
                    directRow.ResultFormula = new ResultFormula
                    {
                        Result = pa * (2 - pa),
                        Formula = ComputeOut.CAP(directRow.BlendAllelies.ElementAt(0), null, lc.OutFormat.Rtf)
                    };
                    directRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.Take(1).ToArray(), lc.OutFormat.Rtf);
                }

                reverseRow.ResultFormula = new ResultFormula
                {
                    Result = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb),
                    Formula = ComputeOut.CAP_R(directRow.BlendAllelies.ElementAt(0), directRow.BlendAllelies.ElementAt(1)),
                };
                reverseRow.FreqAllelies = ComputeOut.Freq(directRow.BlendAllelies.ToArray(), lc.OutFormat.Rtf);

            }
        }
    }
}
