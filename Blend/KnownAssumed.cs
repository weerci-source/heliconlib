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
    public class KnownAssumed : BaseNotify, IComputeMethod
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        public string Code => "00201";

        public bool IsBlend => true;

        public string Name => "BlendWindow_Method2";

        private string _Caption = Common.Res.BlendWindow_Method2;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }
        
        public ObservableCollection<ComputeProfile> Profiles { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public int Count => Profiles.Count;

        public double Ord => 20;

        public ComputeTable Compute()
        {
            throw new NotImplementedException();
        }
    }
}
