using LiteGL.Model;
using System.Collections.Generic;

namespace LiteGL.Compute
{
    public class ComputeRows
    {
        public ComputeRow Direct { get; set; }
        public ComputeRow Reverse {  get; set; }
    }

    /// <summary>
    /// Строка расчета
    /// </summary>
    public class ComputeRow
    {

        /// <summary>
        /// Локус по которому ведется расчет
        /// </summary>
        public Locus Locus { get; set; }

        /// <summary>
        /// Лица участвующие в расчете, из которых составляются аллели локуса
        /// </summary>
        public List<ComputeProfile> ComputeProfiles { get; set; }

        /// <summary>
        /// Флаг показывает является ли локус мутантным (Если аллели от детей не совпадают с аллелями родителя)
        /// </summary>
        public bool IsMutant { get; set; }

        /// <summary>
        /// Общие аллели локуса для вычисляемых лиц 
        /// </summary>
        public List<Allele> MutantAllele { get; set; }

        /// <summary>
        /// Список аллелей по которым ведется расчет
        /// </summary>
        public IEnumerable<Allele> ResearchAllelies {  get; set; } = new List<Allele>();

        /// <summary>
        /// Результат вычисления гипотезы для локуса и формула расчета
        /// </summary>
        public ResultFormula ResultFormula { get; set; }
        public object OutFormat { get; set; }
    }

}