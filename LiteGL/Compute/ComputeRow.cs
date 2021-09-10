using LiteGL.Model;
using System.Collections.Generic;

namespace LiteGL.Compute
{
    interface ComputeRows
    {
        ComputeRow Direct { get; set; }
        ComputeRow Reverse {  get; set; }
    }

    /// <summary>
    /// Строка расчета
    /// </summary>
    interface ComputeRow
    {

        /// <summary>
        /// Локус по которому ведется расчет
        /// </summary>
        Locus Locus { get; set; }

        /// <summary>
        /// Лица участвующие в расчете, из которых составляются аллели локуса
        /// </summary>
        List<ComputeProfile> ComputeProfiles { get; set; }

        /// <summary>
        /// Флаг показывает является ли локус мутантным (Если аллели от детей не совпадают с аллелями родителя)
        /// </summary>
        bool IsMutant { get; set; }

        /// <summary>
        /// Общие аллели локуса для вычисляемых лиц 
        /// </summary>
        List<Allele> MutantAllele { get; set; }

        /// <summary>
        /// Список аллелей по которым ведется расчет
        /// </summary>
        IEnumerable<Allele> ResearchAllelies {  get; set; }

        /// <summary>
        /// Результат вычисления гипотезы для локуса и формула расчета
        /// </summary>
        ResultFormula ResultFormula { get; set; }
        object OutFormat { get; set; }
    }

}