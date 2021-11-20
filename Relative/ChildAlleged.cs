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
    public class ChildAlleged : IComputeMethod
    {
        public ChildAlleged()
        {
            _P = new Fields();
            _P[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _P[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _P.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.PP, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _LR.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.PP });


            Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP }, false);

            Caption = Common.Res.CognationPresenter_MethodOneParent;
            Type = RelativeCommon.Type.r_child_alleged;
            Ord = RelativeCommon.Ord.CA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name}
            };
        }

        private readonly Fields _P;
        private readonly Fields _LR;

        public override Fields Fields
        {
            get
            {
                ComputeOptionType opt = ComputeCommon.SelectedOptions(this);
                Fields res = opt == ComputeOptionType.P ? _P : _LR;
                return res;
            }
        }

        public override void Compute(ComputeTable ct)
        {
            // Проверка возможности проведения расчета
            if ((ct.Reason = ComputeCommon.CheckRelativeReason(this)) != string.Empty)
                return;

            ct.Clear();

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

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies,
                        First = l1.Allelies,
                    };

                    if (ComputeCommon.SelectedOptions(this) == ComputeOptionType.P)
                        calc_P(row);
                    else
                        calc_R(row);

                    ct.Add(row);

                    if (ct.Diff > 2)
                        throw new Exception(PluggersRes.researcherror_allelenotmarched);

                }

                if (ComputeCommon.SelectedOptions(this) == ComputeOptionType.P)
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
                }
                else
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
                }
            }
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }
        }

        /// <summary>
        /// Прямой метод расчета для метода: Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        private void calc_P(ComputeRow row)
        {
            /*  
               N   |   Ребенок(C)  |   Родитель(R) |   Формула 
               1   |   aa          |   an          |   pa*(2 – pa)       
               2   |   ab          |   an или bn   | (pa+pb)*(2-(pa+pb)) 
            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {

                row.DirectResult = pa * (2 - pa);
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectResult = (pa + pb) * (2 - (pa + pb));
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }
        
        /// <summary>
        /// Отношение вероятностей для метода расчета - Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        private void calc_R(ComputeRow row)
        {
            /*  Методичка стр. 57.
             *  Две гипотезы:
             *  1. Родителями являются предполагаемый родитель и неизвестное лицо
             *  2. Родителями являются два неизвестных лица
                
                aa  | an    | pa(2 – pa)                    | (pa(2 – pa))^2
                ab  | an    | pb(2 – pb)                    | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                ab  | ab    | (pa + pb) × (2 – (pa + pb))   | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb

            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectResult = pa * (2 - pa);
                row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);

                row.ReversResult = Math.Pow(pa * (2 - pa), 2);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), null);

                row.Freq = ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);

            }
            else // Локус гетерозиготный
            {
                if (row.Zero.Except(row.First, new AlleleNameComparer()).Count() == 0)
                {
                    // Гетерозиготные  аллели у родителя и ребенка совпадают
                    row.DirectResult = (pa + pb) * (2 - (pa + pb));
                    row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                }
                else
                {
                    row.DirectResult = pa * (2 - pa);
                    row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);
                }

                row.ReversResult = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), row.Zero.ElementAt(1));

                row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);

            }
        }
    }
}
