using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    public class ChildTwoAllegedParents : IComputeMethod
    {
        public ChildTwoAllegedParents()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_alleged_parent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_alleged_parent_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.PP, ComputeFields.LR, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Hide(new ComputeOptionType[] { ComputeOptionType.PP, ComputeOptionType.LR }, false);

            Caption = PluggersRes.r_child_alleged_alleged;
            Type = RelativeCommon.Type.r_child_alleged_alleged;
            Ord = RelativeCommon.Ord.CAA_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
                new ComputeProfile{ Caption = PluggersRes.r_alleged_parent_name},
            };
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
    }
}
