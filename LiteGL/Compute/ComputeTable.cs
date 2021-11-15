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

        #region Properties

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

               
        public void Clear()
        {
            Items.Clear();
            Direct = 0;
            Reverse = 0;
            Diff = 0;
        }

        #endregion


    }


}
