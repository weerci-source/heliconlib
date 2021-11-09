using LiteGL.CommonSet;
using LiteGL.Converters;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable : BaseNotify
    {

        public ComputeTable(IComputeMethod computeMethod)
        {
            ComputeMethod = computeMethod;

            ComputeTableChanaged();
        }

        #region Properties

        /// <summary>
        /// Если вычисляется смесь - true, иначе - false
        /// </summary>
        public bool IsBlend => ComputeCommon.IsBlend(ComputeMethod);

        private string _Reason;
        /// <summary>
        /// A message string containing information about the reasons for not performing the calculation
        /// </summary>
        public string Reason
        {
            get => _Reason;
            set
            {
                _Reason = value;
                if (value != string.Empty)
                    Clear();

                OnPropertyChanged("Reason");
            }
        }

        private IComputeMethod _ComputeMethod;
        /// <summary>
        /// Применяемый метод расчета
        /// </summary>
        public IComputeMethod ComputeMethod
        {
            get => _ComputeMethod;
            set
            {
                _ComputeMethod = value;
            }
        }

        /// <summary>
        /// Строки таблицы
        /// </summary>
        public ObservableCollection<ComputeRows> Items { get; set; } = new ObservableCollection<ComputeRows>();

        /// <summary>
        /// Количество локусов, в которых не совпадают аллели
        /// </summary>
        public int Diff { get; set; } = 0;

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double Direct { get; set; } = 0;

        /// <summary>
        /// 1 / Direct
        /// </summary>
        public double InvertDirect => 1 / Direct;

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        public double Reverse { get; set; }

        /// <summary>
        /// 1 / Reverse
        /// </summary>
        public double InvertReverse => 1 / Reverse;

        /// <summary>
        /// Отношение вероятностей 
        /// Direct / Reverse
        /// </summary>
        public double LR => Direct / Reverse;

        #endregion

        #region Methods

        /// <summary>
        /// Добавление локусов в итоговую таблицу расчета
        /// <param name="rd">Локус расчета прямой гипотезы</param>
        /// <param name="rr">Локус расчета обратной гипотезы</param>
        /// </summary>
        public void Add(ComputeRows rows)
        {
            rows.Index = Items.Count();
            Items.Add(rows);
            if (rows.Direct == null)
                return;

            Diff = rows.Direct.IsMutant ? Diff++ : Diff;
            Direct = Direct == 0 ? rows.Direct.ResultFormula.Result : Direct * rows.Direct.ResultFormula.Result;
            if (rows.Reverse != null)
                Reverse = Reverse == 0 ? rows.Reverse.ResultFormula.Result : Reverse * rows.Reverse.ResultFormula.Result;
        }

        public bool SetProfiles(int idx, Profile cp)
        {

            if (ComputeMethod == null)
            {
                Reason = Common.Res.BlendWindow_Reason8;
                return false;
            }

            ComputeMethod.Profiles[idx].Profile = cp;

            return CheckReason();
        }

        public bool SetMethod(IComputeMethod cm, LinkList<Profile> profiles)
        {
            ComputeMethod = cm;
            if (CheckReason())
                for (int i = 0; i < ComputeMethod.Profiles.Count; i++)
                    ComputeMethod.Profiles[i].Profile = profiles.Currents[i];

            ComputeTableChanaged();
            return CheckReason();
        }

        public void ComputeTableChanaged()
        {
//            OnPropertyChanged("Items");
            OnPropertyChanged("ComputeMethod");
            OnPropertyChanged("IsBlend");
        }

        public void Clear()
        {
            Items.Clear();
            Direct = 0;
            Reverse = 0;
            Diff = 0;
        }

        #endregion

        #region Helper

        /// <summary>
        /// Проверка того, что смесь выбрана и все необходимые профили внесены
        /// </summary>
        /// <returns>True - если нет ошибок</returns>
        private bool CheckReason()
        {
            Reason = string.Empty;

            // Метод должен быть выбран
            if (ComputeMethod == null)
                Reason = Common.Res.BlendWindow_Reason8;

            // Все профили должны быть заполнены
            for (int i = 0; i < ComputeMethod.Profiles.Where(n => !n.IsUnknown).Count(); i++)
                if (ComputeMethod.Profiles[i].Profile == null)
                {
                    Reason = Common.Res.BlendWindow_Reason2;
                    break;
                }

            return Reason == string.Empty;
        }

        #endregion

    }


}
