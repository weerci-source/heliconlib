using LiteGL.CommonSet;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable : BaseNotify
    {

        public ComputeTable ShallowCopy => (ComputeTable) this.MemberwiseClone();
        public ComputeTable DeepCopy  
        {
            get
            {
                ComputeTable other = (ComputeTable)this.MemberwiseClone();
                other.Items = new ObservableCollection<ComputeRow>( this.Items.Select(n=>n));
                return other;
            }
        }

        #region Properties

        private List<string> _Reason = new List<string>();
        /// <summary>
        /// A message string containing information about the reasons for not performing the calculation
        /// </summary>
        public List<string> Reason
        {
            get => _Reason;
            set
            {
                if (value.Count() != 0)
                    Clear();
                _Reason = value;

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
        public double Direct => Items.Where(n=>!n.IsTotal).Select(n => n.DirectResult).Aggregate(1.0, (n, next) => n * next);

        /// <summary>
        /// 1 / Direct
        /// </summary>
        public double InvertDirect => 1 / Direct;

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        public double Reverse => Items.Where(n => !n.IsTotal).Select(n=>n.ReversResult).Aggregate(1.0, (n, next) => n * next);

        /// <summary>
        /// 1 / Reverse
        /// </summary>
        public double InvertReverse => 1 / Reverse;

        /// <summary>
        /// Отношение вероятностей 
        /// Direct / Reverse
        /// </summary>
        public double LR => Direct / Reverse;

        public double Probability => 1.0 / (1.0 + Direct) * 100;

        /// <summary>
        /// Список мутированных локусов
        /// </summary>
        public List<ComputeRow> Mutants => Items.Where(n=>n.IsMutant).ToList();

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
        }

        public void Clear()
        {
            Items.Clear();
            Reason.Clear();
            Diff = 0;
        }

        #endregion


    }


}
