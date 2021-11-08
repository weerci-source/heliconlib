using LiteGL.Model;
using System.Collections.Generic;

namespace LiteGL.Compute
{
    public class ComputeRows
    {
        /// <summary>
        /// Порядковый номер записи в наборе 
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Чередование строк 0 - 1
        /// </summary>
        public int IndexAccount => Index % 2;

        public ComputeRows(ComputeTable parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// Родителькая таблица, которой принадлежит запись
        /// </summary>
        public ComputeTable Parent { get; set; }
        
        /// <summary>
        /// Прямая гипотеза
        /// </summary>
        public ComputeRow Direct { get; set; }
        
        /// <summary>
        /// Обратная гипотеза
        /// </summary>
        public ComputeRow Reverse { get; set; }

        public object obj1 { get; set; }
        public object obj2 { get; set; }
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
        /// Список мутированных аллелей
        /// </summary>
        public List<Allele> MutantAllele { get; set; }

        /// <summary>
        /// Список аллелей смеси по которым ведется расчет
        /// </summary>
        public IEnumerable<Allele> BlendAllelies {  get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей первого лица
        /// </summary>
        public IEnumerable<Allele> FirstAllelies { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей второго лица
        /// </summary>
        public IEnumerable<Allele> SecondAllelies { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей третьего лица
        /// </summary>
        public IEnumerable<Allele> ThirdAllelies { get; set; } = new List<Allele>();

        /// <summary>
        /// Список аллелей третьего лица
        /// </summary>
        public IEnumerable<Allele> FourthAllelies { get; set; } = new List<Allele>();

        /// <summary>
        /// Частоты аллелей
        /// </summary>
        public string FreqAllelies { get; set; }
        
        /// <summary>
        /// Результат вычисления гипотезы для локуса и формула расчета
        /// </summary>
        public ResultFormula ResultFormula { get; set; }
        
    }

}