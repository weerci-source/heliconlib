using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;

namespace Relative
{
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
            new ComputeOptions { Caption = PluggersRes.r_method_option_p, Value = true},
            new ComputeOptions { Caption = PluggersRes.r_method_option_lr, Value = false},
            new ComputeOptions { Caption = PluggersRes.r_method_option_pp, Value = false},
        };

        public int Count => Profiles.Count();

        public double Ord => 101;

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
    }
}
