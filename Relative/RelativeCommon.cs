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
        /// Двое детей и один предполагаемый родитель
        /// </summary>
        public const int CCA_ORD = 102;
        /// <summary>
        /// Трое детей и один предполагаемый родитель
        /// </summary>
        public const int CCCA_ORD = 103;
        /// <summary>
        /// Ребенок, один известный и один предполагаемый родитель
        /// </summary>
        public const int CKA_ORD = 104;
        /// <summary>
        /// Двое детей, один исзвестынй и один предполагаемый родитель
        /// </summary>
        public const int CCKA_ORD = 105;
        /// <summary>
        /// Трое детей, один известный и один предполагаемый родитель
        /// </summary>
        public const int CCCKA_ORD = 106;
        public const int CAA_ORD = 107;
        public const int CСAA_ORD = 108;
        public const int CCCAA_ORD = 109;
        public const int CGV_ORD = 110;
    }
}
