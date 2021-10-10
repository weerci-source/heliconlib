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

namespace Relative
{
    /// <summary>
    /// Родство: Прямой метод расчета
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class Direction : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "10";

        public NC CodeNC => NC.direct;

        public bool IsBlend => false;

        public bool IsLR { get; set; } = true;

        public bool IsPP { get; set; } = true;

        public ComputeType Type => ComputeType.r_direct;

        private string _Caption = PluggersRes.r_method_direct;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.r_child}
        };

        public ObservableCollection<ComputeOptions> Options { get; } = new ObservableCollection<ComputeOptions>
        {
            new ComputeOptions { Caption = PluggersRes.r_method_option_p, Value = true},
            new ComputeOptions { Caption = PluggersRes.r_method_option_lr, Value = false},
            new ComputeOptions { Caption = PluggersRes.r_method_option_pp, Value = false},
        };


        public int Count => Profiles.Count();

        public double Ord { get; set; } = 10;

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
