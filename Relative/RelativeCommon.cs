using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    public class RelativeCommon
    {
        /// <summary>
        /// Прямой метод вычисления
        /// </summary>
        public const int DIREC_ORD = 100;
        /// <summary>
        /// Ребенок и один предполагаемый родитель
        /// </summary>
        public const int CA_ORD = 101;
        /// <summary>
        /// Ребенок и два предполагаемых родителя
        /// </summary>
        public const int CAA_ORD = 102;
        /// <summary>
        /// Ребенок, один известный и один предполагаемый родитель
        /// </summary>
        public const int CKA_ORD = 103;
    }
}
