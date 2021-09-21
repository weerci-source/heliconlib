using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Research;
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
        };

        public int Count => Profiles.Count();

        public double Ord { get; set; } = 10;

        public bool CheckInclude(ComputeTable ct)
        {
            ct.Reason = ComputeCommon.BlendIsConsistOf(Profiles[0].Profile.Locuses, Profiles[1].Profile.Locuses, Profiles[2].Profile.Locuses);
            return ct.Reason == string.Empty;
        }

        public void Compute(ComputeTable ct)
        {
            if (ct.Reason != string.Empty)
                return;

            try
            {
                // Расчет ведется только по общим локусам, поэтому удаляем все не повторяющиеся
                ct.ClearNonSharedLocuses();

                // Генотипы лиц должны составлять генотип смеси
                if (!CheckInclude(ct))
                    return;

                // Правка частот локусов, если выбран расчет по Pmin
                if (Common.Settings.Pmin)
                    CorrectData.PminEx(Profiles);


                //foreach (var item in Includ.CheckAndGetCommonLocuses(listFaces))
                //{
                //    res.Add(CalcMethod._403131(item));

                //    if (res.Diff > 2)
                //        throw new ResearchException(Common.Res.ResearchError_AlleleNotMarched);
                //}


                //return result;
            }
            catch (Exception e)
            {
                ct.Reason = e.Message;
            }
        }

    }
}
