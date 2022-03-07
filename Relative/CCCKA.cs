using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Трое детей, один известный и один предполагаемый родитель (P) [1] стр. 35
    /// </summary>
    public class CCCKA : IComputeMethod
    {
        public CCCKA()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_child;
            Fields[ComputeFields.Third].Caption = PluggersRes.r_known_parent_name;
            Fields[ComputeFields.Fourth].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Formula].Caption = PluggersRes.r_direct_hypothesis;
            Fields[ComputeFields.Result].Caption = Common.Res.CompareWindow_ResultD_1;
            Fields.Hide(new ComputeFields[] { ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_child_child_known_alleged;
            Type = RelativeCommon.TypeOfCompute.r_child_child_child_known_alleged;
            Ord = RelativeCommon.Ord.CCCKA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_known_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
        }

        public override void Compute(ComputeTable ct)
        {
            base.Compute(ct);

            ct.Clear();
            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(5).Select(n => new Profile(n.Profile)).ToList();

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)).Count() != 0)
                    return;

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по первому ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локусы второго ребенка, третьего ребенка, известного и предполагаемого родителя
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l1.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(1));

                    Locus l2 = profiles.ElementAt(2).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l2.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(2));

                    Locus l3 = profiles.ElementAt(3).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l3.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(3));

                    Locus l4 = profiles.ElementAt(4).Locuses.FirstOrDefault(n => n.Name == item.Name);
                    l4.SetValue(HLibCore.Extensions.WpfExtensions.LinkToProfileProperty, profiles.ElementAt(4));

                    // Расчет ведется только по общим локусам
                    if (l1 == null || l2 == null || l3 == null || l4 == null)
                        continue;

                    // Генотип известного и предполагаемых родитей должны содрежать аллели каждого из детей
                    List<string> child = new List<string>();
                    if (!RelativeCommon.ConsistOfParent(new List<Locus> { l3, l4 }, new List<Locus> { item, l1, l2 }, child))
                    {
                        ct.Reason = new List<string> { string.Format(PluggersRes.error_locus_analitics_7, child.Aggregate((n, next) => $"{n} {next}")) };
                        return;
                    }

                    // Отмечаем общие аллели
                    RelativeCommon.SetIsMatchedRelative(item.Allelies.Concat(l1.Allelies).Concat(l2.Allelies), l3.Allelies.Concat(l4.Allelies));

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                        Second = l2.Allelies.AlleleOrder(),
                        Third = l3.Allelies.AlleleOrder(),
                        Fourth = l4.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок 1: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 2: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Ребенок 3: " + row.Second.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Известный родитель: " + row.Third.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Предполагаемый родитель: " + row.Fourth.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));

                    /*
                        В случае, когда генотипы двух или трех детей в исследуемом локусе совпадают, определение вероятности случайного совпадения
                        генетических признаков проводят так же, как и для случаев, когда устанавливается родство между одним ребенком, одним известным
                        родителем и одним предполагаемым родителем или двумя детьми, одним известным родителем и одним предполагаемым родителем.
                    */
                    if (Locus.IsEqualAllele(new List<IEnumerable<Allele>> { row.Zero, row.First, row.Second }))
                    {
                        row = new ComputeRow
                        {
                            Locus = item,
                            Zero = item.Allelies.AlleleOrder(),
                            First = l3.Allelies.AlleleOrder(),
                            Second = l4.Allelies.AlleleOrder(),
                        };

                        CKA.CKA_P(row);

                        row.First = l1.Allelies.AlleleOrder();
                        row.Second = l2.Allelies.AlleleOrder();
                        row.Third = l3.Allelies.AlleleOrder();
                        row.Fourth = l4.Allelies.AlleleOrder();
                    } else if
                        CCKA_P(row);

                    WrieToConsol(row);
                    ct.Add(row);
                }
            }
            catch (Exception e)
            {
                ct.Reason = new List<string> { e.Message };
            }

        }

        private void WrieToConsol(ComputeRow row)
        {
            Debug.WriteLine($"Direct formula: {row.DirectFormula}");
            Debug.WriteLine($"Direct result: {row.DirectResult}");
            Debug.WriteLine($"Freuqency: {row.Freq}");
            Debug.WriteLine("");
        }

        public override void AddLastRow(ComputeTable ct)
        {
            base.AddLastRow(ct);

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

        public override void Report(ComputeTable ct)
        {
            base.Report(ct);

            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                   .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                   .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                   .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                   .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                   .Replace(ReportToWord.D_P2, this.Profiles[2]?.Profile?.Name)
                   .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                   .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
            //new ReportToWord().Upload(Fb.Dictionary.LoadReportFromDb(PluggersRes.settings_temp_relative_cccka_p)?
            //    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
            //    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
            //    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
            //    .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile.Name)
            //    .Replace(ReportToWord.D_PROFILE_3, this.Profiles[3]?.Profile.Name));
        }

    }
}
