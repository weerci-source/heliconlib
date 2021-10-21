using System.Collections.Generic;

namespace LiteGL.CommonSet
{
    public static class Settings
    {
        private static readonly Dictionary<NC, string> _Items = new Dictionary<NC, string>
        {
            { NC.admin, "ADMIN"},
            { NC.user, "USER"},
            { NC.moderator, "MODERATOR" },
            { NC.config, "SETTING"},
            { NC.pswdAdminLength, "ADMIN_LENGTH"},
            { NC.pswdModeratorLength, "MODERATOR_LENGTH"},


            { NC.clear, "CLEAR" },
            { NC.direct, "DIR" },
            { NC.genetable, "GENE" },
            { NC.drun, "D_RUN" },

            { NC.cognition_s, "COGNITION_S"},
            { NC.cognition_ss, "COGNITION_SS"},
            { NC.cognition_ks, "COGNITION_KS"},
            { NC.blend_ss, "BLEND_SS"},
            { NC.blend_ks, "BLEND_KS"},
            { NC.blend_su, "BLEND_SU"},
            { NC.blend_sss, "BLEND_SSS"},
            { NC.blend_kss, "BLEND_KSS"},
            { NC.blend_ksu, "BLEND_KSU"},
            { NC.blend_suu, "BLEND_SUU"},
            { NC.blend_ssu, "BLEND_SSU"},

            { NC.template_ikl, "TEMPLATE_IKL"},
            { NC.template_ik2, "TEMPLATE_IK2" },
            { NC.template_dnk, "TEMPLATE_DNK" },

            { NC.range_profle, "RANGE_PROFLE"},
            { NC.range_locuses, "RANGE_LOCUSES" },
            { NC.range_allele, "RANGE_ALLELE" },

            { NC.range_profle_ik2, "RANGE_PROFLE_IK2"},
            { NC.range_locuses_ik2, "RANGE_LOCUSES_IK2" },
            { NC.range_allele_ik2, "RANGE_ALLELE_IK2" },
        };

        /// <summary>
        /// Возвращает значение для параметра
        /// </summary>
        /// <param name="nc">Ключ параметра</param>
        /// <returns>Значение параметра</returns>
        public static string Item(NC nc) => _Items[nc];

        /// <summary>
        /// Возвращает значение выгрузки в Word параметра
        /// </summary>
        /// <param name="nc">Параметр</param>
        /// <returns>Значение выгрузки в Word</returns>
        public static string ToWord(NC nc) => $"{_Items[nc]}_W";


        /// <summary>
        /// Возвращает значение выгрузки в Excel параметра
        /// </summary>
        /// <param name="nc">Параметр</param>
        /// <returns>Значение выгрузки в Excel</returns>
        public static string ToExcel(NC nc) => $"{_Items[nc]}_E";

    }

    /// <summary>
    /// Список всех отчетов и констант для сохранения в базе данных 
    /// </summary>
    public enum NC
    {
        /// <summary>
        /// Пустой элемент последовательности
        /// </summary>
        none,

        #region Common settings

        /// <summary>
        /// Администратор программы
        /// </summary>
        admin,
        /// <summary>
        /// Пользователь системы с дополнительными правами
        /// </summary>
        moderator,
        /// <summary>
        /// Пользователь программы
        /// </summary>
        user,
        /// <summary>
        /// Конфигурационный файл системы
        /// </summary>
        config,
        /// <summary>
        /// Длина пароля администратора
        /// </summary>
        pswdAdminLength,
        /// <summary>
        /// Длина пароля модератора
        /// </summary>
        pswdModeratorLength,
        /// <summary>
        /// Время запуска программы
        /// </summary>
        drun,
        #endregion

        /// <summary>
        /// Пустой шаблон
        /// </summary>
        clear,

        /// <summary>
        /// Прямой метод расчета
        /// </summary>
        direct,
        /// <summary>
        /// Таблица генотипов
        /// </summary>
        genetable,

        #region Cognation const

        /// <summary>
        /// Ребенок предполагаемый родитель
        /// </summary>
        cognition_s,
        /// <summary>
        /// Два предполагаемых родителя
        /// </summary>
        cognition_ss,
        /// <summary>
        /// Ребенок, известный и предполагаемый родитель
        /// </summary>
        cognition_ks,
        /// <summary>
        /// Два ребенка и один предполагаемый родитель
        /// </summary>
        cognition_ccs,
        /// <summary>
        /// Три ребенка и один предполагаемый родитель
        /// </summary>
        cognition_cccs,
        /// <summary>
        /// Двое детей, один известный и один предполагаемый родитель
        /// </summary>
        cognition_ccks,
        /// <summary>
        /// Трое детей,
        /// </summary>
        cognition_cccks,
        /// <summary>
        /// Двое детей и два предполагаемых родителя
        /// </summary>
        cognition_ccss,
        /// <summary>
        /// Трое детей и два предполагаемых родителя
        /// </summary>
        cognition_ccсss,
        /// <summary>
        /// Ребенок, бабушка/дедушка, проверяемый родитель
        /// </summary>
        cognition_cgv,
        /// <summary>
        /// Ребенок, известный родитель, бабушка(дедушка), проверяемый родитель
        /// </summary>
        cognition_ckgv,
        #endregion

        #region Blend const

        /// <summary>
        /// Сместь двух лиц, два предполагаемых лица
        /// </summary>
        blend_ss,
        /// <summary>
        /// Смесь двух лиц, одно известное, одно предполагаемое
        /// </summary>
        blend_ks,
        /// <summary>
        /// Смесь двух лиц, одно предполагаемое, другое неизвестное
        /// </summary>
        blend_su,
        /// <summary>
        /// Смесь трех лиц, три предполагаемых лица
        /// </summary>
        blend_sss,
        /// <summary>
        /// Смесь трех лиц, одно известное и два предполагаемых
        /// </summary>
        blend_kss,
        /// <summary>
        /// Смесь трех лиц, одно известное, одно предполагаемое и одно неизвестное
        /// </summary>
        blend_ksu,
        /// <summary>
        /// Смесь трех лиц, одно предполагаемое, два неизвестных
        /// </summary>
        blend_suu,
        /// <summary>
        /// Смесь трех лиц, два предполагаемых и одно неизвестное
        /// </summary>
        blend_ssu,

        #endregion

        #region Card const
        /// <summary>
        /// Шаблон карточки ИКЛ
        /// </summary>
        template_ikl,
        /// <summary>
        /// Шаблон карточки ИК-2
        /// </summary>
        template_ik2,
        /// <summary>
        /// Шаблон карточки ДНК
        /// </summary>
        template_dnk,
        /// <summary>
        /// Range of Excel where will added profile value for ikl
        /// </summary>
        range_profle_ik2,
        /// <summary>
        ///  Range of Excel where will added locuses value for ikl
        /// </summary>
        range_locuses_ik2,
        /// <summary>
        /// Range of Excel where will added allelies value for ikl
        /// </summary>
        range_allele_ik2,
        /// <summary>
        /// Range of Excel where will added profile value
        /// </summary>
        range_profle,
        /// <summary>
        ///  Range of Excel where will added locuses value
        /// </summary>
        range_locuses,
        /// <summary>
        /// Range of Excel where will added allelies value
        /// </summary>
        range_allele,
        #endregion
    }

    //public static class DictionaryExtension
    //{
    //    public static string ToExcel(this Dictionary<NC, string> data, NC key)
    //    {
    //        if (data.TryGetValue(key, out string innerData))
    //            return $"{innerData}_excel";
    //        return "";
    //    }

    //    public static string ToWord(this Dictionary<NC, string> data, NC key)
    //    {
    //        if (data.TryGetValue(key, out string innerData))
    //            return $"{innerData}_word";
    //        return "";
    //    }

    //}
}
