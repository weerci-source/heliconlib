using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blend
{
    public static class BlendCommon
    {
        public static class Ord
        {
            /// <summary>
            /// Прямая иденификация
            /// </summary>
            public const int DIR_ORD = 90;
            /// <summary>
            /// Смесь 2-х лиц (2 предполагаемых лица) (P) — [2]
            /// </summary>
            public const int AA_ORD = 100;

            /// <summary>
            /// Смесь 2-х лиц (1 известное + 1 предполагаемое) 
            /// </summary>
            public const int KA_ORD = 101;

            /// <summary>
            /// Смесь 2-х лиц (1 предполагаемое + 1 неизвестное)
            /// </summary>
            public const int AU_ORD = 103;

            /// <summary>
            /// Смесь 3-х лиц: 3 предполагаемых лица
            /// </summary>
            public const int AAA_ORD = 104;

            /// <summary>
            /// Смесь 3-х лиц: 1 известное + 2 предполагаемых
            /// </summary>
            public const int KAA_ORD = 105;

            /// <summary>
            /// Смесь 3-х лиц: 1 известное + 1 предполагаемое + 1 неизвестное
            /// </summary>
            public const int KAU_ORD = 106;

            /// <summary>
            /// Смесь 3-х лиц: 1 предполагаемое + 2 неизвестных
            /// </summary>
            public const int AUU_ORD = 107;

            /// <summary>
            /// Смесь 3-х лиц: 2 предполагаемых + 1 неизвестное
            /// </summary>
            public const int AAU_ORD = 108;
        }
    
        public static class Type
        {
            #region blend

            /// <summary>
            /// Прямой метод расчета
            /// </summary>
            public const string r_direct = "r_direct";
            /// <summary>
            /// Смесь двух лиц: два предполагаемых лица
            /// </summary>
            public const string b_allaged_alleged = "b_allaged_alleged";
            /// <summary>
            /// Смесь двух лиц: одно известное, одно предполагаемое
            /// </summary>
            public const string b_known_alleged = "b_known_alleged";
            /// <summary>
            /// Смесь двух лиц: одно предполагаемое, одно неизвестное
            /// </summary>
            public const string b_alleged_unknown = "b_alleged_unknown";
            /// <summary>
            /// Смесь трех лиц: три предполагаемых лица
            /// </summary>
            public const string b_alleged_alleged_alleged = "b_alleged_alleged_alleged";
            /// <summary>
            /// Смесь трех лиц: одно известное и два предполагаемых
            /// </summary>
            public const string b_known_alleged_alleged = "b_known_alleged_alleged";
            /// <summary>
            /// Смесь трех лиц: известное, предполагаемое и неизвестное
            /// </summary>
            public const string b_known_alleged_unknown = "b_known_alleged_unknown";
            /// <summary>
            /// Смесь трех лиц: предполагаемое и два неизвестных
            /// </summary>
            public const string b_alleged_unknown_unknown = "b_alleged_unknown_unknown";
            /// <summary>
            /// Смесь трех лиц: два предполагаемых и одно неизвестное
            /// </summary>
            public const string b_alleged_alleged_unknown = "b_alleged_alleged_unknown";
            #endregion
        }
    }
}
