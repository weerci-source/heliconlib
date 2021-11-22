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
using lc = LiteGL.Compute;

namespace Relative
{
    /// <summary>
    /// Метод расчета - двое детей и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class TwoChildrenAlleged : IComputeMethod
    {
        public TwoChildrenAlleged()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.PP, ComputeFields.P });

            Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP, ComputeOptionType.P }, false);

            Caption = PluggersRes.r_child_child_alleged;
            Type = RelativeCommon.Type.r_child_child_alleged;
            Ord = RelativeCommon.Ord.CCA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        /// <summary>
        /// Два ребенка и один предполагаемый родитель Пособие стр. 69
        /// В случае, когда генотипы двух детей в исследуемом локусе совпадают, то определение вероятностей проводят так же, как и для 
        /// случая, когда устанавливается родство между одним ребенком и одним предполагаемым родителем.
        /// Когда генотипы детей различются возможны две гипотезы:
        /// 1. родителями детей являются предполагаемый родитель и неизвестное лицо
        /// 2. родителями детей являются два неизвестных лица.
        /// </summary>
        /// <param name="ct"></param>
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

                    // Получаем локусы второго ребенка и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null)
                        continue;

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies, l2.Allelies });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.OrderBy(n=>n.Name).ToList(),
                        First = l1.Allelies.OrderBy(n => n.Name).ToList(),
                        Second = l2.Allelies.OrderBy(n => n.Name).ToList()
                    };

                    // Если аллели в локусе для обоих детей совпадают, то расчет ведется также как и для случая 
                    // ребенок - один предполагаемый родитель
                    if (Locus.IsEqualAllele(row.Zero, row.First))
                    {
                        CommonMethods.CA_R(row);
                    }
                    else
                    {
                        // Ребенок гомозиготен 
                        if (Locus.IsGM(item))
                            _Calc_GM(row);
                        else
                            _Calc_GT(row);
                            row.Freq = ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
                    }

                    ct.Add(row);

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

        /// <summary>
        /// Расчет для случая, когда ребенок гомозиготен
        /// </summary>
        /// <param name="row"></param>
        private void _Calc_GM(ComputeRow row)
        {
            Allele a = row.Zero[0];

            // Если аллели локуса второго ребенка и родителя совпадают
            if (Locus.IsEqualAllele(row.First, row.Second)) 
            {
                row.DirectFormula = ComputeOut.P_GA(a, out double res);
                row.DirectResult = 2 * res;
                string _2papb = ComputeOut.P_GT(a, Locus.DiffAllelies(row.First, row.Second)[0], out double res1);
                row.ReversFormula = $"2 * {ComputeOut.P_GA(a, out res)} * {_2papb} - {_2papb} * {_2papb}";
                row.ReversResult = row.DirectResult * res1 - (res1 * res1);

                row.Freq = ComputeOut.Freq(row.Second, lc.OutFormat.Rtf);
                return;
            }

            // Если аллели локуса родителя и второго ребенка пересекаются по аллелю первого
            if (Locus.HasCommon(a, row.First, row.Second))
            {
                row.DirectFormula = ComputeOut.P_GT(a, row.First[1], out double res);
                row.DirectResult = res;
                row.ReversFormula = $"2 * {ComputeOut.P_GA(a, out double res1)} * {row.DirectFormula} - {row.DirectFormula} * {row.DirectFormula}";
                row.ReversResult = 2 *res1 * res - (res * res);
                return;
            }

            // Если локус второго ребенка гомозиготен
            if (row.First.Count == 1)
            {
                row.DirectFormula = ComputeOut.P_GT(row.Zero[0], row.First[1], out double res);
                row.DirectResult = res;
                row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                row.ReversResult = res * res;
                row.Freq = ComputeOut.Freq(row.Second, lc.OutFormat.Rtf);
            }
            else
            {
                List<Allele> diff = Locus.DiffAllelies(row.First, row.Second);  
                List<Allele> all = Locus.AllAllelies(new List<IEnumerable<Allele>> { row.First, row.Second });  

                Allele a1 = diff[0];
                Allele a2 = diff[1];
                row.DirectFormula = ComputeOut.P_GT(a1, a2, out double res);
                row.DirectResult = res;

                row.ReversFormula = $"2 * {ComputeOut.P_GT(a, all[1], out double res1)} * {ComputeOut.P_GT(a, all[2], out double res2)}";
                row.ReversResult = 2 * res1 * res2;
                row.Freq = ComputeOut.Freq(all, lc.OutFormat.Rtf);
            }
        }

        /// <summary>
        /// Расчет для случвая, когда ребенок гетерозиготен
        /// </summary>
        /// <param name="row"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void _Calc_GT(ComputeRow row)
        {
            throw new NotImplementedException();
        }
    }
}
