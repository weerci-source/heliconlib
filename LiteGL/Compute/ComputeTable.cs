using System.Collections.Generic;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable
    {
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
        int Diff { get; set; }

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        double Direct { get; set; }
        /// <summary>
        /// 1 / Direct
        /// </summary>
        double InvertDirect => 1 / Direct;

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        double Reverse { get; set; }
        /// <summary>
        /// 1 / Reverse
        /// </summary>
        double InvertReverse => 1 / Reverse;

        /// <summary>
        /// Отношение вероятностей 
        /// Direct / Reverse
        /// </summary>
        double LR => Direct / Reverse;

    }
}
