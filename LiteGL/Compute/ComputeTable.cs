using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    interface ComputeTable
    {
        /// <summary>
        /// Применяемый метод расчета
        /// </summary>
        ComputeMethod ComputeMethod { get; set; }

        /// <summary>
        /// Если вычисляется смесь - true, иначе - false
        /// </summary>
        bool IsBlend { get; set; }

        /// <summary>
        /// Список лиц, участвующих в расчете
        /// </summary>
        List<ComputeProfile> ComputeProfiles { get; set; }

        /// <summary>
        /// Поакзывает, что расчет содержит значения для отношения гипотез
        /// </summary>
        bool IsLR {  get; set; }

        /// <summary>
        /// Строки таблицы
        /// </summary>
        List<ComputeRows> Items { get; set; }

        /// <summary>
        /// Добавление локусов в итоговую таблицу расчета
        /// <param name="rd">Локус расчета прямой гипотезы</param>
        /// <param name="rr">Локус расчета обратной гипотезы</param>
        /// </summary>
        void Add(ComputeRows rows);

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
        double InvertDirect { get; set; }

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        double Reverse { get; set; }
        /// <summary>
        /// 1 / Reverse
        /// </summary>
        double InvertReverse { get; set; }

        /// <summary>
        /// Отношение вероятностей 
        /// Direct / Reverse
        /// </summary>
        double LR { get; set; }

    }
}
