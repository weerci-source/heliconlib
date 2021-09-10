using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Compute
{
    /// <summary>
    /// Класс представляет пару значений результат расчета и формулу расчета
    /// </summary>
    public class ResultFormula
    {
        public double Result { get; set; }
        public string Formula { get; set; }

        /// <summary>
        /// К текущему строковому выражению формулы добавляются новые члены
        /// </summary>
        /// <param name="s"></param>
        public void Add(string s)
        {
            Formula += s;
        }
    }
}
