using LiteGL.CommonSet;
using System.Collections.Generic;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable
    {
        public ComputeTable()
        {
            Reason = Common.Res.BlendWindow_Reason8;
        }

        /// <summary>
        /// Flag indicating that the calculation was completed successfully
        /// </summary>
        public bool IsAborted => !string.IsNullOrEmpty(Reason);
        
        /// <summary>
        /// A message string containing information about the reasons for not performing the calculation
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Применяемый метод расчета
        /// </summary>
        public IComputeMethod ComputeMethod { get; set; }

        /// <summary>
        /// Если вычисляется смесь - true, иначе - false
        /// </summary>
        public bool IsBlend { get; set; } = true;

        /// <summary>
        /// Список лиц, участвующих в расчете
        /// </summary>
        public List<ComputeProfile> ComputeProfiles { get; set; } = new List<ComputeProfile>();

        /// <summary>
        /// Поакзывает, что расчет содержит значения для отношения гипотез
        /// </summary>
        public bool IsLR { get; set; }

        /// <summary>
        /// Строки таблицы
        /// </summary>
        public List<ComputeRows> Items { get; set; } = new List<ComputeRows>();

        /// <summary>
        /// Добавление локусов в итоговую таблицу расчета
        /// <param name="rd">Локус расчета прямой гипотезы</param>
        /// <param name="rr">Локус расчета обратной гипотезы</param>
        /// </summary>
        public void Add(ComputeRows rows)
        {
            Items.Add(rows);
        }

        /// <summary>
        /// Количество локусов, в которых не совпадают аллели
        /// </summary>
        public int Diff { get; set; }

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double Direct { get; set; }
        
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

    }
}
