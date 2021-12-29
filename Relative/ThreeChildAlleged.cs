using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using lc = LiteGL.Compute;
using System.Text;
using System.Threading.Tasks;
using LiteGL.Reports;
using LiteGL.Data;

namespace Relative
{
    /// <summary>
    /// Трое детей и один предполагаемый родитель
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class ThreeChildAlleged : IComputeMethod
    {
        public ThreeChildAlleged()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.LR }, true);
            ComputeCommon.SetOptions(this, ComputeOptionType.LR);

            Caption = PluggersRes.r_child_child_child_alleged;
            Type = RelativeCommon.Type.r_child_child_child_alleged;
            Ord = RelativeCommon.Ord.CCCA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        /// <summary>
        /// Трое детей и один предполагаемый родитель Пособие стр. 68
        /// Когда генотипы трех детей в исследуемом локусе совпадают, определение вероятностей проводят так же, как и в случаях, когда
        /// устанавливается родство между одним ребенком и одним предполагаемым родителем.
        /// Возможны следующие гипотезы:
        /// 1. родителями детей являются предполагаемый родитель и неизвестное лицо
        /// 2. родителями детей являются два неизвестных лица
        /// </summary>
        /// <param name="ct"></param>
        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(4).Select(n => new Profile(n.Profile)).ToList();

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)) != string.Empty)
                    return;


                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы детей и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null)
                        continue;

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + item.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + l1.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 3: " + l2.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + l3.Allelies.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    // Генотип предполагаемого родителя должен содрежать аллели каждого из детей
                    if (!Locus.IncludeAnyAllelies(item.Allelies, l3.Allelies) ||
                        !Locus.IncludeAnyAllelies(l1.Allelies, l3.Allelies) ||
                        !Locus.IncludeAnyAllelies(l2.Allelies, l3.Allelies))
                    {
                        ct.Reason = PluggersRes.r_list_allele_error_1;
                        return;
                    }

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { l3.Allelies, item.Allelies, l1.Allelies, l2.Allelies });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder()
                    };

                    // Если аллели в локусе для всех детей совпадают, то расчет ведется также как и для случая 
                    // ребенок - один предполагаемый родитель
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Third }))
                    {
                        CommonMethods.CA_R(row);
                    }
                    else
                    {
                        // Ребенок гомозиготен 
                        if (Locus.IsGM(item.Allelies))
                            _Calc_GM(row);
                        else
                            _Calc_GT(row);
                    }
                    row.Freq = ComputeOut.Freq(Locus.AllAllelies(new List<IList<Allele>> { row.Zero, row.First, row.Second }), lc.OutFormat.Rtf);

                    Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
                    Debug.WriteLine($"Freuqency: {row.Freq}");
                    Debug.WriteLine("");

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

        public override void Report(ComputeTable ct)
        {
            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                .Replace(ReportToWord.D_P2, this.Profiles[2]?.Profile?.Name)
                .Replace(ReportToWord.D_P3, this.Profiles[3]?.Profile?.Name)
                .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
        }

        /// <summary>
        /// Расчет для случая, когда ребенок гомозиготен
        /// </summary>
        /// <param name="row"></param>
        private void _Calc_GM(ComputeRow row)
        {
            List<Allele> ca = Locus.CommonAllelies(row.Zero, row.Second);

            if (ca.Count > 0 && row.First.Count > 1 && row.Second.Count > 1)
            // Если у перового и третьего ребенка есть совпадающие аллели и они гетерозиготны
            {

                row.DirectFormula = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res);
                row.DirectResult = res;
                row.ReversFormula = $"2 * {ComputeOut.P_GT(row.First[0], row.First[1], out double res1)} * " +
                    $"{ComputeOut.P_GT(row.Second[0], row.Second[1], out double res2)}";
                row.ReversResult = 2 * res1 * res2;
                return;
            }

            // Если локус второго ребенка гомозиготен
            if (row.First.Count == 1)
            {
                row.DirectFormula = ComputeOut.P_GT(row.Second[0], row.Second[1], out double res);
                row.DirectResult = res;
                row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                row.ReversResult = res * res;
                return;
            }

            // Если локус третьего ребенка гомозиготен
            if (row.Second.Count == 1)
            {
                row.DirectFormula = ComputeOut.P_GT(row.First[0], row.First[1], out double res);
                row.DirectResult = res;
                row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                row.ReversResult = res * res;
                return;
            }

            // Если аллели первого и третьего ребенка не совпадают
            if (ca.Count == 0)
            {
                List<Allele> diff = Locus.DiffAllelies(row.First, row.Second);

                row.DirectFormula = ComputeOut.P_GT(diff[0], diff[1], out double res);
                row.DirectResult = res;

                row.ReversFormula = $"2 * {ComputeOut.P_GT(row.Third[0], row.Third[1], out double res1)} * " +
                    $"{row.DirectFormula}";
                row.ReversResult = 2 * res1 * res;
                return;
            }
        }

        /// <summary>
        /// Расчет для случвая, когда ребенок гетерозиготен
        /// </summary>
        /// <param name="row"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void _Calc_GT(ComputeRow row)
        {
            List<Allele> ca = Locus.CommonAllelies(row.First, row.Second);

            // Если генотипы второго и трерьего ребенка имеют общие аллели и гетерозиготны 
            if (ca.Count > 0 && row.First.Count > 1 && row.Second.Count > 1)
            {
                row.DirectFormula = $"{ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res)} + " +
                        $"{ComputeOut.P_GT(row.Second[0], row.Second[1], out double res1)}";
                row.DirectResult = res + res1;

                row.ReversFormula = $"2 * {ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double r_res)} * " +
                    $"{ComputeOut.P_GT(row.Second[0], row.Second[1], out double r_res1)} + 2 * " +
                    $"{ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double r_res2)} * " +
                    $"{ComputeOut.P_GT(row.First[0], row.First[1], out double r_res3)} + 2 * " +
                    $"{ComputeOut.P_GT(row.First[0], row.First[1], out double r_res4)} * " +
                    $"{ComputeOut.P_GT(row.Second[0], row.Second[1], out double r_res5)}";

                row.ReversResult = 2 * r_res * r_res1 + 2 * r_res2 * r_res3 + 2 * r_res4 * r_res5;
            }

            // Если второй ребенок гомозиготен
            if (row.First.Count == 1)
            {
                row.DirectFormula = $"{ComputeOut.P_GT(row.Zero[0], row.Zero[1], out double res)}";
                row.DirectResult = res;

                row.ReversFormula = $"{row.DirectFormula} * {row.DirectFormula}";
                row.ReversResult = row.DirectResult * row.DirectResult;

                return;
            }

            // Если генотипы второго и третьего ребенка не имеют общих аллелей
            if (ca.Count == 0)
            {
                List<Allele> commonChild = Locus.AllAllelies(new List<IList<Allele>> { row.Zero, row.First, row.Second });
                List<Allele> diffChild = Locus.DiffAllelies(row.Third, commonChild);

                row.DirectFormula = $"{ComputeOut.P_GT(diffChild[0], diffChild[1], out double res)}";
                row.DirectResult = res;

                row.ReversFormula = $"2 * {ComputeOut.P_GT(diffChild[0], diffChild[1], out double res1)} * " +
                    $"{ComputeOut.P_GT(row.Third[0], row.Third[1], out double res2)}";
                row.ReversResult = 2 * res1 * res2;
            }
            return;
        }

    }
}
