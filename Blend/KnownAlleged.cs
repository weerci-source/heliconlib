using LiteGL.CommonSet;
using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blend
{
    /// <summary>
    /// Смесь 2-х лиц (1 известное + 1 предполагаемое) 
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class KnownAlleged : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "021";

        public bool IsBlend => true;

        public string Name => "b_method_known_alleged";

        private string _Caption = PluggersRes.b_method_known_alleged;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }

        public ObservableCollection<ComputeProfile> Profiles => new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{ Caption = PluggersRes.blend_persons},
            new ComputeProfile{ Caption = PluggersRes.blend_known_person},
            new ComputeProfile{ Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = string.Empty},
        };

        public int Count => Profiles.Count;

        public double Ord { get; set; } = 20;

        public bool CheckInclude(ComputeTable ct)
        {
            throw new NotImplementedException();
        }

        public void Compute(ComputeTable ct)
        {
            throw new NotImplementedException();
        }
    }
}
