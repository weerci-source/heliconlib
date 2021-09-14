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
    /// Смесь 2-х лиц (2 предполагаемых лица) (P) — [2]
    /// </summary>
    [Export(typeof(IComputeMethod))]
    public class TwoAllegedPersons : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "011";
        
        public bool IsBlend => true;

        public string Name => "Blend_two_alleged_persons"; 
        
        private string _Caption = PluggersRes.b_method_two_alleged;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }

        public ObservableCollection<ComputeProfile> Profiles { get; } = new ObservableCollection<ComputeProfile>
        {
            new ComputeProfile{Caption = PluggersRes.blend_name},
            new ComputeProfile{Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{Caption = PluggersRes.blend_allaged_person},
            new ComputeProfile{ Caption = string.Empty},    
        };

        public int Count => Profiles.Count();

        public double Ord { get; set; } = 10;

        public ComputeTable Compute()
        {
            throw new NotImplementedException();
        }
    }
}
