using LiteGL.Model;
using System.Collections.Generic;

namespace LiteGL.Compute
{

    /// <summary>
    /// Строка расчета 
    /// </summary>
    public class ComputeRow
    {

        #region Meta

        /// <summary>
        /// Порядковый номер записи в наборе 
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Чередование строк 0 - 1
        /// </summary>
        public int IndexAccount => Index % 2;


        /// <summary>
        /// Лица участвующие в расчете, из которых составляются аллели локуса
        /// </summary>
        public List<ComputeProfile> ComputeProfiles { get; set; }

        /// <summary>
        /// Флаг показывает является ли локус мутантным (Если аллели от детей не совпадают с аллелями родителя)
        /// </summary>
        public bool IsMutant => MutantAllele.Count > 0;

        /// <summary>
        /// Список мутированных (не совпавших) аллелей
        /// </summary>
        public List<Allele> MutantAllele { get; set; }

        /// <summary>
        /// Если true - значит это итоговая строка и она не должна участвовать в расчетах
        /// </summary>
        public bool IsTotal { get; set; } = false;

        public object obj1 { get; set; }
        public object obj2 { get; set; }


        #endregion

        #region Properties


        /// <summary>
        /// Локус по которому ведется расчет
        /// </summary>
        public Locus Locus { get; set; }

        /// <summary>
        /// Список аллелей смеси по которым ведется расчет
        /// </summary>
        public IList<Allele> Zero { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей первого лица
        /// </summary>
        public IList<Allele> First { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей второго лица
        /// </summary>
        public IList<Allele> Second { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей третьего лица
        /// </summary>
        public IList<Allele> Third { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей третьего лица
        /// </summary>
        public IList<Allele> Fourth { get; set; } = new List<Allele>();

        /// <summary>
        /// Частоты аллелей
        /// </summary>
        public string Freq { get; set; }

        /// <summary>
        /// Результат вычисления прямой гипотезы
        /// </summary>
        public double DirectResult { get; set; }

        /// <summary>
        /// Формула расчета прямой гипотезы
        /// </summary>
        public string DirectFormula { get; set; }

        /// <summary>
        /// Результат вычисления обратной гипотезы
        /// </summary>
        public double ReversResult { get; set; }

        /// <summary>
        /// Формула расчета обратной гипотезы
        /// </summary>
        public string ReversFormula { get; set; }

        #endregion

    }

}