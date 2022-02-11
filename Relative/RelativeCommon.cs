using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    public static class RelativeCommon
    {
        public static class Ord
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
            /// <summary>
            /// Двое детей и один предполагаемый родитель
            /// </summary>
            public const int CCA_ORD = 104;
            /// <summary>
            /// Трое детей и один предполагаемый родитель
            /// </summary>
            public const int CCCA_ORD = 105;
        }

        public static class Type
        {
            #region Relative

            
            /// <summary>
            /// Ребенок и один предполагаемый родитель
            /// </summary>
            public const string r_child_alleged = "r_child_alleged";
            /// <summary>
            /// Ребенок и два предполагаемых родителя
            /// </summary>
            public const string r_child_alleged_alleged = "r_child_alleged_alleged";
            /// <summary>
            /// Два ребенка и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_alleged = "r_child_child_alleged";
            /// <summary>
            /// Три ребенка и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_child_alleged = "r_child_child_child_alleged";
            /// <summary>
            /// Ребенок, один известный и один предполагаемый родитель
            /// </summary>
            public const string r_child_known_alleged = "r_child_known_alleged";
            /// <summary>
            /// Двое детей, один известный и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_known_alleged = "r_child_child_known_alleged";
            /// <summary>
            /// Трое детей, один исзвествный и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_child_known_alleged = "r_child_child_child_known_alleged";
            /// <summary>
            /// Двое детей и два предполагаемых родителя
            /// </summary>
            public const string r_child_child_alleged_alleged = "r_child_child_alleged_alleged";
            /// <summary>
            /// Трое детей и два предполагаемых родителя
            /// </summary>
            public const string r_child_child_child_alleged_alleged = "r_child_child_child_alleged_alleged";
            /// <summary>
            /// Ребенок, бабушка(дудушка), проверяемый родитель
            /// </summary>
            public const string r_child_grand_verifed = "r_child_grand_verifed";
            /// <summary>
            /// Ребенок, известный родитель, бабушка(дедушка), проверяемый родитель
            /// </summary>
            public const string r_child_known_grand_verified = "r_child_known_grand_verified";
            /// <summary>
            /// Проверяемое лицо и предполагаемая бабушка (дедушка)
            /// </summary>
            public const string r_checked_person_allaged_progenitor = "r_checked_person_allaged_progenitor ";
            /// <summary>
            /// Проверяемое лицо, предполагаемые бабушка и дедушка
            /// </summary>
            public const string r_checked_person_allaged_grandf_grandm = "r_checked_person_allaged_grandf_grandm";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка)
            /// </summary>
            public const string r_checked_person_allaged_parent_allaged_granparent = "r_checked_person_allaged_parent_allaged_granparent";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка
            /// </summary>
            public const string r_checked_person_allaged_parent_allaged_grndm_allaged_grandf = "r_checked_person_allaged_parent_allaged_grndm_allaged_grandf";
            /// <summary>
            /// Проверяемое лицо и один предполагаемый брат (сестра)
            /// </summary>
            public const string r_checked_person_allaged_sibling = "r_checked_person_allaged_sibling";
            /// <summary>
            /// Проверяемое лицо и два предполагаемых брата (сестры)
            /// </summary>
            public const string r_checked_person_alaged_sibling_allaged_sibling = "r_checked_person_alaged_sibling_allaged_sibling";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра)
            /// </summary>
            public const string r_checked_person_alleged_parent_alleged_sibling = "r_checked_person_alleged_parent_alleged_sibling";

            #endregion

        }
    }
}
