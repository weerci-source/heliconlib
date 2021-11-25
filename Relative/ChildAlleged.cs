using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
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
                        Zero = item.Allelies.AlleleOrder(),
                        First = l1.Allelies.AlleleOrder(),
                    };

                    if (ComputeCommon.SelectedOptions(this) == ComputeOptionType.P)
                        CommonMethods.CA_D(row);
                    else
                        CommonMethods.CA_R(row);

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
    }
}
