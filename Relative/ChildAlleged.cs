using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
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
            _P.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            _LR = new Fields();
            _LR[ComputeFields.Zero].Caption = PluggersRes.r_child;
            _LR[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            _LR.Hide(new ComputeFields[] { ComputeFields.Second, ComputeFields.Third, ComputeFields.Fourth });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P, ComputeOptionType.LR }, true);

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
                Fields res = ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P ? _P : _LR;
                return res;
            }
        }

        public override void Compute(ComputeTable ct)
        {
            ct.Clear();

            try
            {
                // Копирование профилей
                List<Profile> profiles = Profiles.Where(n => n.Profile != null).Take(2).Select(n => new Profile(n.Profile)).ToList();

                // Проверка возможности проведения расчета
                if ((ct.Reason = ComputeCommon.CheckRelativeReason(profiles, this)) != string.Empty)
                    return;

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.Pmin(profiles.ToList());

                foreach (Locus item in profiles.ElementAt(0).Locuses.LocusOrderEx()/*Расчет ведется по ребенку*/)
                {
                    // Удаление не расчетных локусов или локусов с отсутствующими аллелями
                    if (!item.AllowCalc || item.Allelies.Count == 0)
                        continue;

                    // Получаем локус предполагаемого родителя, по имени локуса ребенка
                    Locus l1 = profiles.ElementAt(1).Locuses.FirstOrDefault(n => n.Name == item.Name);

                    // Если локус у родителя не найден - пропускаем такой локус. Расчет ведется только по совпадающим локусам
                    if (l1 == null)
                        continue;

                    // Отмечаем общие аллели
                    ComputeCommon.SetIsMatchedProperty(new List<IEnumerable<Allele>> { item.Allelies, l1.Allelies });

                    ComputeRow row = new ComputeRow
                    {
                        Locus = item,
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                    };

                    Debug.WriteLine(item.Name);
                    Debug.WriteLine("Ребенок: " + row.Zero.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Родитель: " + row.First.Select(n => n.Name).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты ребенка: " + row.Zero.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));
                    Debug.WriteLine("Частоты родителя: " + row.First.Select(n => n.Freq.ToString("E3")).Aggregate((n, next) => n + ", " + next));

                    // Проверка наличия мутаций - генотипы ребенка и родителя должны пересекаться
                    IEnumerable<Allele> mut = row.Zero.Intersect(row.First, new AlleleIdNameComparer());
                    
                    row.IsMutant = mut.Count() == 0;
                    if(row.IsMutant && ct.Diff + 1 /*Мутированный локус еще не внесен в таблицу, но уже есть*/ > Common.Settings.MutationCount) 
                    {
                        ct.Clear();
                        ct.Reason = PluggersRes.error_count_mutation;
                        return;
                    }

                    if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                        CommonMethods.CA_D(row);
                    else
                        CommonMethods.CA_R(row);

                    //Debug.WriteLine($"Direct formula: {row.DirectFormula}");
                    Debug.WriteLine($"Direct result: {row.DirectResult}");
                    //Debug.WriteLine($"Reverse formula: {row.ReversFormula}");
                    Debug.WriteLine($"Reverse result: {row.ReversResult}");
                    //Debug.WriteLine($"Freuqency: {row.Freq}");

                    ct.Add(row);

                    Debug.WriteLine($"Total result: {ct.Direct:E3}");
                    Debug.WriteLine($"Diff: {ct.Diff}");
                    Debug.WriteLine("");

                }

                if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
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

        public override void Report(ComputeTable ct)
        {
            if (ComputeCommon.SelectedOptionsType(this) == ComputeOptionType.P)
                new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_1RES, RtfExcelOut.DoubleToReport(1 / ct.Direct))
                    .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile.Name)
                    .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile.Name));
            else
            {
                new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type + ComputeCommon.SelectedOptionsType(this))?
                    .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                    .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                    .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                    .Replace(ReportToWord.D_P1, this.Profiles[1]?.Profile?.Name)
                    .Replace(ReportToWord.D_SMES, this.Profiles[0]?.Profile?.Name)
                    .Replace(ReportToWord.D_PP, RtfExcelOut.DoubleToReport(ct.LR)));
            }
        }
    }
}
