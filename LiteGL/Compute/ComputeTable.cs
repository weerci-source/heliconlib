using LiteGL.CommonSet;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable : BaseNotify
    {

        #region Properties

        private string _Reason = string.Empty;
        /// <summary>
        /// A message string containing information about the reasons for not performing the calculation
        /// </summary>
        public string Reason
        {
            get => _Reason;
            set
            {
                _Reason = value ?? string.Empty;
                if (value != string.Empty)
                    Clear();

                OnPropertyChanged("Reason");
            }
        }

        /// <summary>
        /// Строки таблицы
        /// </summary>
        public ObservableCollection<ComputeRow> Items { get; set; } = new ObservableCollection<ComputeRow>();

        /// <summary>
        /// Количество локусов, в которых не совпадают аллели
        /// </summary>
        public int Diff { get; set; } = 0;

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double Direct { get; set; } = 1;

        /// <summary>
        /// 1 / Direct
        /// </summary>
        public double InvertDirect => 1 / Direct;

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        public double Reverse { get; set; } = 1;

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
        public void Add(ComputeRow row)
        {
            row.Index = Items.Count();
            Items.Add(row);

            if (row.IsTotal)
                return;

            Diff = row.IsMutant ? Diff + 1 : Diff;
            Direct = Direct == 1 ? row.DirectResult : Direct * row.DirectResult;
            Reverse = Reverse == 1 ? row.ReversResult : Reverse * row.ReversResult;
        }

        public void Clear()
        {
            Items.Clear();
            Direct = 1;
            Reverse = 1;
            Diff = 0;
        }

        #endregion


    }


}
