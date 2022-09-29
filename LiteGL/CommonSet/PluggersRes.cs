using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SQLite;
using System.Runtime.CompilerServices;

namespace LiteGL.CommonSet
{
    /// <summary>
    /// A class for extracting localized strings from a database
    /// The class is formed automatically, starting from the line "// End of the permanent part of the file", so you can not change the location of the lines up to this value
    /// </summary>
    public static class PluggersRes
    {
        private static Dictionary<string, string> _Dic = new Dictionary<string, string>();
        public static event PropertyChangedEventHandler StaticPropertyChanged;

        public static void LoadResoruces()
        {
            using (SQLiteConnection con = new SQLiteConnection("Data Source=hel.res;"))
            {
                con.Open();
                using (SQLiteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText =
                        $"select e.name, case when f.value is null then e.value else f.value end value  from LG_ENGLAND e left join LG_{GetLang(Common.Settings.Lang)} f on f.name = e.name ";
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        if (r.HasRows)
                        {
                            _Dic.Clear();

                            while (r.Read())
                                _Dic.Add(r[0].ToString().ToLower(), r[1].ToString());
                            
                            foreach (var prop in typeof(PluggersRes).GetProperties())
                            {
                                prop.SetValue(null, _Dic[prop.Name]);
                                StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(prop.Name));
                            }
                                
                        }
                    }
                }
            }

        }

        public static string GetLang(int idLang)
        {
            switch (idLang)
            {
                case 1:
                    return "RUSSIA";
                default:
                    return "ENGLAND";
            }
        }

        // End of the permanent part of the file

        /// <summary>
        /// Add allele, Добавить аллель
        /// </summary>
        public static string allele_add { get; set; } = "Добавить аллель";

        /// <summary>
        /// Edit allele, Редактировать аллель
        /// </summary>
        public static string allele_edit { get; set; } = "Редактировать аллель";

        /// <summary>
        /// Frequency, Частота
        /// </summary>
        public static string allele_freq { get; set; } = "Частота";

        /// <summary>
        /// Alleles, Аллели
        /// </summary>
        public static string allele_name { get; set; } = "Аллели";

        /// <summary>
        /// Alleles, Аллели
        /// </summary>
        public static string allele_names { get; set; } = "Аллели";

        /// <summary>
        /// A mixture of 3 persons: 2 alleged + 1 unknown, Смесь 3-х лиц: 2 предполагаемых + 1 неизвестное
        /// </summary>
        public static string b_method_2_alleged_unknown { get; set; } = "Смесь 3-х лиц: 2 предполагаемых + 1 неизвестное";

        /// <summary>
        /// A mixture of 3 persons: 3 alleged persons, Смесь 3-х лиц: 3 предполагаемых лица
        /// </summary>
        public static string b_method_3_alleged { get; set; } = "Смесь 3-х лиц: 3 предполагаемых лица";

        /// <summary>
        /// A mixture of 3 persons: 1 alleged + 2 unknown, Смесь 3-х лиц: 1 предполагаемое + 2 неизвестных
        /// </summary>
        public static string b_method_alleged_2_unknown { get; set; } = "Смесь 3-х лиц: 1 предполагаемое + 2 неизвестных";

        /// <summary>
        /// A mixture of 2 persons: 1 alleged + 1 unknown, Смесь 2-х лиц: 1 предполагаемое + 1 неизвестное
        /// </summary>
        public static string b_method_alleged_unknown { get; set; } = "Смесь 2-х лиц: 1 предполагаемое + 1 неизвестное";

        /// <summary>
        /// A mixture of 3 persons: 1 known + 2 alleged, Смесь 3-х лиц: 1 известное + 2 предполагаемых
        /// </summary>
        public static string b_method_known_2_alleged { get; set; } = "Смесь 3-х лиц: 1 известное + 2 предполагаемых";

        /// <summary>
        /// A mixture of two persons: 1 known + 1 alleged, Смесь двух лиц: 1 известное + 1 предполагаемое
        /// </summary>
        public static string b_method_known_alleged { get; set; } = "Смесь двух лиц: 1 известное + 1 предполагаемое";

        /// <summary>
        /// A mixture of 3 persons: 1 known + 1 alleged + 1 unknown, Смесь 3-х лиц: 1 известное + 1 предполагаемое + 1 неизвестное
        /// </summary>
        public static string b_method_known_alleged_unknown { get; set; } = "Смесь 3-х лиц: 1 известное + 1 предполагаемое + 1 неизвестное";

        /// <summary>
        /// A mixture of 2 persons: two alleged persons, Смесь 2-х лиц: два предполагаемх лица
        /// </summary>
        public static string b_method_two_alleged { get; set; } = "Смесь 2-х лиц: два предполагаемх лица";

        /// <summary>
        /// Alleged , Предполагаемое
        /// </summary>
        public static string blend_allaged_person { get; set; } = "Предполагаемое";

        /// <summary>
        /// First person, Первое лицо
        /// </summary>
        public static string blend_first_person { get; set; } = "Первое лицо";

        /// <summary>
        /// Known, Известное
        /// </summary>
        public static string blend_known_person { get; set; } = "Известное";

        /// <summary>
        /// Methods of calculation, Методы расчета
        /// </summary>
        public static string blend_methods_name { get; set; } = "Методы расчета";

        /// <summary>
        /// Blend, Смесь
        /// </summary>
        public static string blend_name { get; set; } = "Смесь";

        /// <summary>
        /// Persons, Лица
        /// </summary>
        public static string blend_persons { get; set; } = "Лица";

        /// <summary>
        /// Reporting, Отчетность
        /// </summary>
        public static string blend_reports { get; set; } = "Отчетность";

        /// <summary>
        /// Second person, Второе лицо
        /// </summary>
        public static string blend_second_person { get; set; } = "Второе лицо";

        /// <summary>
        /// Third person, Третье лицо
        /// </summary>
        public static string blend_third_person { get; set; } = "Третье лицо";

        /// <summary>
        /// A mixture of 2 persons: two alleged persons, Смесь 2-х лиц: два предполагаемх лица
        /// </summary>
        public static string blend_two_alleged_persons { get; set; } = "Смесь 2-х лиц: два предполагаемх лица";

        /// <summary>
        /// Unknown, Неизвестное
        /// </summary>
        public static string blend_unknown_person { get; set; } = "Неизвестное";

        /// <summary>
        /// Cancel, Отменить
        /// </summary>
        public static string button_cancel { get; set; } = "Отменить";

        /// <summary>
        /// Close, Закрыть
        /// </summary>
        public static string button_close { get; set; } = "Закрыть";

        /// <summary>
        /// Ok, Ok
        /// </summary>
        public static string button_ok { get; set; } = "Ok";

        /// <summary>
        /// Average, Среднее
        /// </summary>
        public static string calc_average { get; set; } = "Среднее";

        /// <summary>
        /// (average), (средняя)
        /// </summary>
        public static string calc_avg_annotation_avg { get; set; } = "(средняя)";

        /// <summary>
        /// (median), (медиана)
        /// </summary>
        public static string calc_avg_annotation_median { get; set; } = "(медиана)";

        /// <summary>
        /// (real), (фактическая)
        /// </summary>
        public static string calc_avg_annotation_real { get; set; } = "(фактическая)";

        /// <summary>
        /// Calculation method, Метод расчета
        /// </summary>
        public static string calc_calculation_method { get; set; } = "Метод расчета";

        /// <summary>
        /// The number of decimal places displayed:, Количество отображаемых знаков после запятой:
        /// </summary>
        public static string calc_decimal_places { get; set; } = "Количество отображаемых знаков после запятой:";

        /// <summary>
        /// From base, Из базы
        /// </summary>
        public static string calc_from_base { get; set; } = "Из базы";

        /// <summary>
        /// Yes, it''s a mutation, Да, это мутация
        /// </summary>
        public static string calc_is_mutation { get; set; } = "Да, это мутация";

        /// <summary>
        /// No, I''s a genotype error. Calculate without them., Нет, это ошибка в генотипе. Рассчитать без них.
        /// </summary>
        public static string calc_is_no_mutation { get; set; } = "Нет, это ошибка в генотипе. Рассчитать без них.";

        /// <summary>
        /// Median, Медиана
        /// </summary>
        public static string calc_median { get; set; } = "Медиана";

        /// <summary>
        /// Mutations, Мутации
        /// </summary>
        public static string calc_mutation_caption { get; set; } = "Мутации";

        /// <summary>
        /// No common alleles have been identified in these locuses, В данных локусах не выявлены общие аллели
        /// </summary>
        public static string calc_no_common_locus { get; set; } = "В данных локусах не выявлены общие аллели";

        /// <summary>
        /// Parents, Родители
        /// </summary>
        public static string calc_parents { get; set; } = "Родители";

        /// <summary>
        /// Confirm the presence of the mutation!, Подтвердите наличие мутации!
        /// </summary>
        public static string calc_presence_mutation { get; set; } = "Подтвердите наличие мутации!";

        /// <summary>
        /// Progenitors, Прародители
        /// </summary>
        public static string calc_progenitors { get; set; } = "Прародители";

        /// <summary>
        /// Calculations, Расчеты
        /// </summary>
        public static string calc_research { get; set; } = "Расчеты";

        /// <summary>
        /// Siblings, Сиблинги
        /// </summary>
        public static string calc_siblings { get; set; } = "Сиблинги";

        /// <summary>
        /// Type of calculation, Тип расчета
        /// </summary>
        public static string calc_type_calculation { get; set; } = "Тип расчета";

        /// <summary>
        /// Frequency profile used:, Используемый профиль  частот:
        /// </summary>
        public static string calc_used_population { get; set; } = "Используемый профиль  частот:";

        /// <summary>
        /// Exponential, Экспоненциальный
        /// </summary>
        public static string calc_view_exp { get; set; } = "Экспоненциальный";

        /// <summary>
        /// Numeric, Числовой
        /// </summary>
        public static string calc_view_numeric { get; set; } = "Числовой";

        /// <summary>
        /// Next >>, Далее >>
        /// </summary>
        public static string common_next { get; set; } = "Далее >>";

        /// <summary>
        /// Do you really want to delete the selected allelies?, Вы действительно хотите удалить выбранные аллели?
        /// </summary>
        public static string confirm_allele_delete { get; set; } = "Вы действительно хотите удалить выбранные аллели?";

        /// <summary>
        /// Do you really want to delete the selected locuses?, Вы действительно хотите удалить выбранные локусы?
        /// </summary>
        public static string confirm_locus_delete { get; set; } = "Вы действительно хотите удалить выбранные локусы?";

        /// <summary>
        /// Do you really want to delete the selected populations?, Вы действительно хотите удалить выбранные популяции?
        /// </summary>
        public static string confirm_pop_delete { get; set; } = "Вы действительно хотите удалить выбранные популяции?";

        /// <summary>
        /// Confirmation of population removal, Подтверждение на удаление популяции
        /// </summary>
        public static string confirm_pop_delete_name { get; set; } = "Подтверждение на удаление популяции";

        /// <summary>
        /// Do you really want to delete the selected synonym?, Вы действительно хотите удалить выбранные синонимы?
        /// </summary>
        public static string confirm_synonym_delete { get; set; } = "Вы действительно хотите удалить выбранные синонимы?";

        /// <summary>
        /// There cannot be two mutations at the same locus at the same time, В одном локусе не может быть одновременно две мутации
        /// </summary>
        public static string error_count_in_locus_mutation { get; set; } = "В одном локусе не может быть одновременно две мутации";

        /// <summary>
        /// The number of mutations in locuses exceeds the specified limit, Число мутаций в локусах превышает заданный предел
        /// </summary>
        public static string error_count_mutation { get; set; } = "Число мутаций в локусах превышает заданный предел";

        /// <summary>
        /// This population is the default population. To delete it, you need to select another element, the default population., Эта популяция является популяцией по умолчанию. Чтобы ее удалить, надо выбрать другую популящию популяцией по умолчанию.
        /// </summary>
        public static string error_do_not_delete_default_population { get; set; } = "Эта популяция является популяцией по умолчанию. Чтобы ее удалить, надо выбрать другую популящию популяцией по умолчанию.";

        /// <summary>
        /// Profile file upload error, Ошибка загрузки файла профиля
        /// </summary>
        public static string error_load_profile_file { get; set; } = "Ошибка загрузки файла профиля";

        /// <summary>
        /// The number of different alleles at the {0} locus is more than four., Количество различных аллелей в локусе {0} более четырех.
        /// </summary>
        public static string error_locus_analitics_1 { get; set; } = "Количество различных аллелей в локусе {0} более четырех.";

        /// <summary>
        /// The locus {0} contains a homozygous profile {1}. The number of different alleles, in the presence of a homozygous profile, cannot be more than three., Локус {0} содержит гомозиготный профиль {1}. Количество различных аллелей, при наличии гомозиготного профиля не может быть больше трех.
        /// </summary>
        public static string error_locus_analitics_2 { get; set; } = "Локус {0} содержит гомозиготный профиль {1}. Количество различных аллелей, при наличии гомозиготного профиля не может быть больше трех.";

        /// <summary>
        /// The locus {0} contains two homozygous profiles: {1} and {2}. The number of different alleles in this case cannot be more than two., Локус {0} содержит два гомзиготных профиля: {1} и {2}. Количество различных аллелей в этом случае не может быть больше двух.
        /// </summary>
        public static string error_locus_analitics_3 { get; set; } = "Локус {0} содержит два гомзиготных профиля: {1} и {2}. Количество различных аллелей в этом случае не может быть больше двух.";

        /// <summary>
        /// The parent at locus {0} must be heterozygous., Родитель в локусе {0} должен быть гетерозиготен.
        /// </summary>
        public static string error_locus_analitics_4 { get; set; } = "Родитель в локусе {0} должен быть гетерозиготен.";

        /// <summary>
        /// The parents at locus {0} must be heterozygous., Родители в локусе {0} должны быть гетерозиготеными.
        /// </summary>
        public static string error_locus_analitics_5 { get; set; } = "Родители в локусе {0} должны быть гетерозиготеными.";

        /// <summary>
        /// The locus {0} contains four different alleles. In this case, the alleles of the child {1} cannot coincide with the alleles of the parent {2}., Локус {0} содержит четыре разных аллеля. В этом случае аллели ребенка {1} не могут совпадать с аллелями родителя {2}.
        /// </summary>
        public static string error_locus_analitics_6 { get; set; } = "Локус {0} содержит четыре разных аллеля. В этом случае аллели ребенка {1} не могут совпадать с аллелями родителя {2}.";

        /// <summary>
        /// The genotypes of the parents must contain alleles of each of the children {0}, Генотипы родителей должны содержать аллели каждого из детей {0}
        /// </summary>
        public static string error_locus_analitics_7 { get; set; } = "Генотипы родителей должны содержать аллели каждого из детей {0}";

        /// <summary>
        /// The genotype of the child {0} does not contain alleles from the genotype of the parent {1} in locus {2}., Генотип ребенка {0} не содержит аллелей из генотипа родителя {1} в локусе {2}.
        /// </summary>
        public static string error_locus_analitics_8 { get; set; } = "Генотип ребенка {0} не содержит аллелей из генотипа родителя {1} в локусе {2}.";

        /// <summary>
        /// The profile does not contain calculated locuses, Профиль не содержит расчетных локусов
        /// </summary>
        public static string error_no_calc_locuses { get; set; } = "Профиль не содержит расчетных локусов";

        /// <summary>
        /// The frequency of occurrence in the population is not set for all alleles of the profile, Не для всех аллелей профиля заданы частоты встречаемости в популяции
        /// </summary>
        public static string error_no_freq_for_allele { get; set; } = "Не для всех аллелей профиля заданы частоты встречаемости в популяции";

        /// <summary>
        /// Mutations have been detected. This calculation method is not intended for calculations with mutations., Обнаружены мутации. Этот метод расчета не предназначен для вычислений с мутациями.
        /// </summary>
        public static string error_no_mutation_compute { get; set; } = "Обнаружены мутации. Этот метод расчета не предназначен для вычислений с мутациями.";

        /// <summary>
        /// This version of the program does not support the selected calculation method, Эта версия программы не поддерживает выбранный  метод расчета
        /// </summary>
        public static string error_not_method_in_version { get; set; } = "Эта версия программы не поддерживает выбранный  метод расчета";

        /// <summary>
        /// The subsystem for creating and editing locuses not connected., Не подключена подсистема создания и редактирования локусов. 
        /// </summary>
        public static string error_plugg_locus_not_found { get; set; } = "Не подключена подсистема создания и редактирования локусов. ";

        /// <summary>
        /// The subsystem for calculating mixtures is not connected., Не подключена подсистема расчета смесей. 
        /// </summary>
        public static string error_plugg_mixed_not_found { get; set; } = "Не подключена подсистема расчета смесей. ";

        /// <summary>
        /// The kinship calculation subsystem is not connected., Не подключена подсистема расчета родства. 
        /// </summary>
        public static string error_plugg_relative_not_found { get; set; } = "Не подключена подсистема расчета родства. ";

        /// <summary>
        /// The subsystem for settings is not connected., Не подключена подсистема установки настроек. 
        /// </summary>
        public static string error_plugg_settings_not_found { get; set; } = "Не подключена подсистема установки настроек. ";

        /// <summary>
        /// The string must not be empty, Строка не должна быть пустой
        /// </summary>
        public static string exception_emty_string { get; set; } = "Строка не должна быть пустой";

        /// <summary>
        /// The probability value cannot be less than 0 and greater than 1, Значение вероятности не может быть меньше 0 и больше 1
        /// </summary>
        public static string exception_freq_out_range { get; set; } = "Значение вероятности не может быть меньше 0 и больше 1";

        /// <summary>
        /// The frequency of occurrence cannot be greater than 1, Частота встречаемости не может быть больше 1
        /// </summary>
        public static string exception_min_freq { get; set; } = "Частота встречаемости не может быть больше 1";

        /// <summary>
        /// The expression must be a number, Выражение должно быть числом
        /// </summary>
        public static string exception_not_double { get; set; } = "Выражение должно быть числом";

        /// <summary>
        /// Clear all, Очистить все
        /// </summary>
        public static string gene_clear_all { get; set; } = "Очистить все";

        /// <summary>
        /// Invert selection, Инвертировать выбор
        /// </summary>
        public static string gene_invert_selection { get; set; } = "Инвертировать выбор";

        /// <summary>
        /// Select all, Выбрать все
        /// </summary>
        public static string gene_select_all { get; set; } = "Выбрать все";

        /// <summary>
        /// Add locus, Добавить локус
        /// </summary>
        public static string locus_add { get; set; } = "Добавить локус";

        /// <summary>
        /// Add allele, Добавить аллель
        /// </summary>
        public static string locus_add_allele { get; set; } = "Добавить аллель";

        /// <summary>
        /// Reset the manually entered mutation frequency, Сбросить, введенную вручную частоту мутации
        /// </summary>
        public static string locus_clear_mutation { get; set; } = "Сбросить, введенную вручную частоту мутации";

        /// <summary>
        /// Delete locus, Удалить локус
        /// </summary>
        public static string locus_del { get; set; } = "Удалить локус";

        /// <summary>
        /// Delete allele, Удалить аллель
        /// </summary>
        public static string locus_del_allele { get; set; } = "Удалить аллель";

        /// <summary>
        /// Min. Frequency:, Мин. Частота:
        /// </summary>
        public static string locus_dlg_min_freq { get; set; } = "Мин. Частота:";

        /// <summary>
        /// Mutation frequency:, Частота мутации:
        /// </summary>
        public static string locus_dlg_mutant { get; set; } = "Частота мутации:";

        /// <summary>
        /// Name of locus:, Имя локуса:
        /// </summary>
        public static string locus_dlg_name { get; set; } = "Имя локуса:";

        /// <summary>
        /// Move down, Вниз
        /// </summary>
        public static string locus_down { get; set; } = "Вниз";

        /// <summary>
        /// Edit locus, Редактировать локус
        /// </summary>
        public static string locus_edit { get; set; } = "Редактировать локус";

        /// <summary>
        /// Edit allele, Редактировать аллель
        /// </summary>
        public static string locus_edit_allele { get; set; } = "Редактировать аллель";

        /// <summary>
        /// Upload locuses to Excel, Выгрузить локусы в Excel
        /// </summary>
        public static string locus_excel { get; set; } = "Выгрузить локусы в Excel";

        /// <summary>
        /// Locuses, Локусы
        /// </summary>
        public static string locus_name { get; set; } = "Локусы";

        /// <summary>
        /// Synonyms, Синонимы
        /// </summary>
        public static string locus_synonym { get; set; } = "Синонимы";

        /// <summary>
        /// Participates in calculations, Участвует в расчетах
        /// </summary>
        public static string locus_take_calc { get; set; } = "Участвует в расчетах";

        /// <summary>
        /// Move up, Вверх
        /// </summary>
        public static string locus_up { get; set; } = "Вверх";

        /// <summary>
        /// Tile cascade, Окна каскадом
        /// </summary>
        public static string main_cascade { get; set; } = "Окна каскадом";

        /// <summary>
        /// Tiled horizontally, Окна горизонтально
        /// </summary>
        public static string main_horizontal { get; set; } = "Окна горизонтально";

        /// <summary>
        /// Actions, Действия
        /// </summary>
        public static string main_menu_actions { get; set; } = "Действия";

        /// <summary>
        /// Compare, Сравнить
        /// </summary>
        public static string main_menu_actions_compare { get; set; } = "Сравнить";

        /// <summary>
        /// Export of cards, Экспорт кароточек
        /// </summary>
        public static string main_menu_actions_export_cards { get; set; } = "Экспорт кароточек";

        /// <summary>
        /// Export of profiles, Экспорт профилей
        /// </summary>
        public static string main_menu_actions_export_profile { get; set; } = "Экспорт профилей";

        /// <summary>
        /// Table of genotypes, Таблица генотипов
        /// </summary>
        public static string main_menu_actions_gene_table { get; set; } = "Таблица генотипов";

        /// <summary>
        /// Administration, Администрирование
        /// </summary>
        public static string main_menu_administrations { get; set; } = "Администрирование";

        /// <summary>
        /// Controls/Experts, Контроли/Эксперты
        /// </summary>
        public static string main_menu_administrations_control_expert { get; set; } = "Контроли/Эксперты";

        /// <summary>
        /// Locuses, Локусы
        /// </summary>
        public static string main_menu_administrations_locuses { get; set; } = "Локусы";

        /// <summary>
        /// Settings, Настройки
        /// </summary>
        public static string main_menu_administrations_settings { get; set; } = "Настройки";

        /// <summary>
        /// Close project, Закрыть проект
        /// </summary>
        public static string main_menu_close_project { get; set; } = "Закрыть проект";

        /// <summary>
        /// Calculations, Расчеты
        /// </summary>
        public static string main_menu_counting { get; set; } = "Расчеты";

        /// <summary>
        /// Kinship, Родство
        /// </summary>
        public static string main_menu_counting_kinship { get; set; } = "Родство";

        /// <summary>
        /// Mixture, Смесь
        /// </summary>
        public static string main_menu_counting_mixture { get; set; } = "Смесь";

        /// <summary>
        /// File, Файл
        /// </summary>
        public static string main_menu_file { get; set; } = "Файл";

        /// <summary>
        /// Help, Помощь
        /// </summary>
        public static string main_menu_help { get; set; } = "Помощь";

        /// <summary>
        /// About, О программе
        /// </summary>
        public static string main_menu_help_about { get; set; } = "О программе";

        /// <summary>
        /// Viewing Help, Просмотр справвки
        /// </summary>
        public static string main_menu_help_look { get; set; } = "Просмотр справвки";

        /// <summary>
        /// Load project, Загрузить проект
        /// </summary>
        public static string main_menu_load_project { get; set; } = "Загрузить проект";

        /// <summary>
        /// New project, Новый проект
        /// </summary>
        public static string main_menu_new_project { get; set; } = "Новый проект";

        /// <summary>
        /// Save project, Сохранить проект
        /// </summary>
        public static string main_menu_save_project { get; set; } = "Сохранить проект";

        /// <summary>
        /// From file, Из файла
        /// </summary>
        public static string main_status_bar_from_file { get; set; } = "Из файла";

        /// <summary>
        /// Tile vertically, Окна вертикально
        /// </summary>
        public static string main_vertical { get; set; } = "Окна вертикально";

        /// <summary>
        /// (control\\expert), (контроль\\эксперт)
        /// </summary>
        public static string mdi_control_expert { get; set; } = "(контроль\\эксперт)";

        /// <summary>
        /// (created), (создан)
        /// </summary>
        public static string mdi_created { get; set; } = "(создан)";

        /// <summary>
        /// (from file), (из файла)
        /// </summary>
        public static string mdi_from_file { get; set; } = "(из файла)";

        /// <summary>
        /// The allele name must be unique, Имя аллели должно быть уникально
        /// </summary>
        public static string message_allele_unique { get; set; } = "Имя аллели должно быть уникально";

        /// <summary>
        /// _(copy), _(копия)
        /// </summary>
        public static string message_copy { get; set; } = "_(копия)";

        /// <summary>
        /// The unloading of the cards is completed. The cards are saved by the path ''{0}'', Выгрузка карточек завершена. Карточки сохранены в директории: ''{0}''
        /// </summary>
        public static string message_export_card_down { get; set; } = "Выгрузка карточек завершена. Карточки сохранены в директории: ''{0}''";

        /// <summary>
        /// Profile upload is complete. Profiles are saved in the directory: ''{0}'', Выгрузка профилей завершена. Профили сохранены в директории: ''{0}''
        /// </summary>
        public static string message_export_profile_down { get; set; } = "Выгрузка профилей завершена. Профили сохранены в директории: ''{0}''";

        /// <summary>
        /// The locus name must be unique, Имя локуса должно быть уникально
        /// </summary>
        public static string message_locus_unique { get; set; } = "Имя локуса должно быть уникально";

        /// <summary>
        /// Name of population must be unique, Имя популящии должно быть уникально
        /// </summary>
        public static string message_pop_unique { get; set; } = "Имя популящии должно быть уникально";

        /// <summary>
        /// Profiles exported to file: ''{0}'', Профили экспортированы в файл: ''{0}''
        /// </summary>
        public static string message_profilies_loaded { get; set; } = "Профили экспортированы в файл: ''{0}''";

        /// <summary>
        /// The synonym nameы for locusуы must be unique, Имена синонимов для локуса должны быть уникальны
        /// </summary>
        public static string message_synonym_unique { get; set; } = "Имена синонимов для локуса должны быть уникальны";

        /// <summary>
        /// Import and export are available in the full version of the program, Импорт и экспорт доступны в полной версии программы
        /// </summary>
        public static string message_trial_data_import_export { get; set; } = "Импорт и экспорт доступны в полной версии программы";

        /// <summary>
        /// Data modification is available only in the full version of the program, Изменение данных доступно только в полной версии программы
        /// </summary>
        public static string message_trial_data_modification { get; set; } = "Изменение данных доступно только в полной версии программы";

        /// <summary>
        /// Messages, Сообщения
        /// </summary>
        public static string messages_caption { get; set; } = "Сообщения";

        /// <summary>
        /// Method for calculating mutation frequencies:, Метод расчета частот мутаций:
        /// </summary>
        public static string method_calc_avg { get; set; } = "Метод расчета частот мутаций:";

        /// <summary>
        /// Displaying values:, Отображение значений:
        /// </summary>
        public static string method_view_result { get; set; } = "Отображение значений:";

        /// <summary>
        /// Maximum number of mutations:, Максимальное количество мутаций:
        /// </summary>
        public static string number_mutation { get; set; } = "Максимальное количество мутаций:";

        /// <summary>
        /// mut., mut.
        /// </summary>
        public static string p_mut { get; set; } = "mut.";

        /// <summary>
        /// Create population, Создать популяцию
        /// </summary>
        public static string pop_add { get; set; } = "Создать популяцию";

        /// <summary>
        /// Delete population, Удалить популяцию
        /// </summary>
        public static string pop_del { get; set; } = "Удалить популяцию";

        /// <summary>
        /// Edit population, Редактировать популяцию
        /// </summary>
        public static string pop_edit { get; set; } = "Редактировать популяцию";

        /// <summary>
        /// Export of population, Экспорт популяции
        /// </summary>
        public static string pop_export { get; set; } = "Экспорт популяции";

        /// <summary>
        /// Import of population, Импорт популяции
        /// </summary>
        public static string pop_import { get; set; } = "Импорт популяции";

        /// <summary>
        /// Population, Популяция
        /// </summary>
        public static string pop_name { get; set; } = "Популяция";

        /// <summary>
        /// The population on which the current one is based, Популяция, на которой основана текущая
        /// </summary>
        public static string pop_on_founded { get; set; } = "Популяция, на которой основана текущая";

        /// <summary>
        /// Add population, Новая популяция
        /// </summary>
        public static string population_add { get; set; } = "Новая популяция";

        /// <summary>
        /// When creating a population based on another one, new loci and alleles are created for a new population. Data on loci and alleles, including names and frequencies of occurrence are copied., При создании популяции, на основе другой, для новой популяции создаются новые локусы и аллели. Данные по локусам и аллелям, в том числе имена и частоты встречаемсти копируются.
        /// </summary>
        public static string population_create_warning { get; set; } = "При создании популяции, на основе другой, для новой популяции создаются новые локусы и аллели. Данные по локусам и аллелям, в том числе имена и частоты встречаемсти копируются.";

        /// <summary>
        /// Edit population, Редактировать популяцию
        /// </summary>
        public static string population_edit { get; set; } = "Редактировать популяцию";

        /// <summary>
        /// Population, Популяция
        /// </summary>
        public static string population_name { get; set; } = "Популяция";

        /// <summary>
        /// Profile, Профиль
        /// </summary>
        public static string profile_name { get; set; } = "Профиль";

        /// <summary>
        /// The project is saved by the path: ''{0}'', Проект сохранен по пути: ''{0}''
        /// </summary>
        public static string project_is_saved { get; set; } = "Проект сохранен по пути: ''{0}''";

        /// <summary>
        /// Project, Проект
        /// </summary>
        public static string project_title { get; set; } = "Проект";

        /// <summary>
        /// Alleged parent, Предполагаемый родитель
        /// </summary>
        public static string r_alleged_parent_name { get; set; } = "Предполагаемый родитель";

        /// <summary>
        /// Alleged sibling, Предполагаемый брат (сестра)
        /// </summary>
        public static string r_alleged_sibling_name { get; set; } = "Предполагаемый брат (сестра)";

        /// <summary>
        /// Brother/Sister, Брат/Сестра
        /// </summary>
        public static string r_brother_name { get; set; } = "Брат/Сестра";

        /// <summary>
        /// The number of different alleles cannot be more than four, Число различных аллелей не может быть больше четырех
        /// </summary>
        public static string r_calc_error_count_alleles_4 { get; set; } = "Число различных аллелей не может быть больше четырех";

        /// <summary>
        /// In the presence of a homozygous profile, the number of alleles cannot be more than three, При наличии гомозиготного профиля число аллелей не может быть больше трех
        /// </summary>
        public static string r_calc_error_count_one_gm_alleles { get; set; } = "При наличии гомозиготного профиля число аллелей не может быть больше трех";

        /// <summary>
        /// In the presence of two different homozygous profiles, the number of alleys cannot exceed two, При наличии двух различных гомозиготных профилей, число аллей не может превышать двух
        /// </summary>
        public static string r_calc_error_count_two_gm_alleles { get; set; } = "При наличии двух различных гомозиготных профилей, число аллей не может превышать двух";

        /// <summary>
        /// If there are four alleles, the parents must be heterozygous, При наличии четырех аллелей, родители должны быть гетерозиготны
        /// </summary>
        public static string r_calc_error_gt_four_alleles { get; set; } = "При наличии четырех аллелей, родители должны быть гетерозиготны";

        /// <summary>
        /// In the presence of four alleles, the genotype of the child cannot coincide with the genotype of one of the parents, При наличии четырех аллелей, генотип ребенка не может совпадать с генотипом одного из родителей
        /// </summary>
        public static string r_calc_error_gt_four_child_equal_parent { get; set; } = "При наличии четырех аллелей, генотип ребенка не может совпадать с генотипом одного из родителей";

        /// <summary>
        /// The person being checked and two alleged brothers (sisters), Проверяемое лицо и два предполагаемых брата (сестры)
        /// </summary>
        public static string r_checked_person_alaged_sibling_allaged_sibling { get; set; } = "Проверяемое лицо и два предполагаемых брата (сестры)";

        /// <summary>
        /// The person being checked, the alleged grandparents, Проверяемое лицо, предполагаемые бабушка и дедушка
        /// </summary>
        public static string r_checked_person_allaged_grandf_grandm { get; set; } = "Проверяемое лицо, предполагаемые бабушка и дедушка";

        /// <summary>
        /// The person being checked, the alleged parent and the alleged grandmother (grandfather), Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка)
        /// </summary>
        public static string r_checked_person_allaged_parent_allaged_granparent { get; set; } = "Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка)";

        /// <summary>
        /// The person being checked, the alleged parent and the alleged grandparents, Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка
        /// </summary>
        public static string r_checked_person_allaged_parent_allaged_grndm_allaged_grandf { get; set; } = "Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка";

        /// <summary>
        /// The person being checked and the alleged grandmother (grandfather), Проверяемое лицо и предполагаемая бабушка (дедушка)
        /// </summary>
        public static string r_checked_person_allaged_progenitor { get; set; } = "Проверяемое лицо и предполагаемая бабушка (дедушка)";

        /// <summary>
        /// The person being checked and one alleged brother (sister), Проверяемое лицо и один предполагаемый брат (сестра)
        /// </summary>
        public static string r_checked_person_allaged_sibling { get; set; } = "Проверяемое лицо и один предполагаемый брат (сестра)";

        /// <summary>
        /// The person being checked, the alleged parent and one alleged brother (sister), Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра)
        /// </summary>
        public static string r_checked_person_alleged_parent_alleged_sibling { get; set; } = "Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра)";

        /// <summary>
        /// Child, Ребенок
        /// </summary>
        public static string r_child { get; set; } = "Ребенок";

        /// <summary>
        /// Child and two alleged parents, Ребенок и два предполагаемых родителя
        /// </summary>
        public static string r_child_alleged_alleged { get; set; } = "Ребенок и два предполагаемых родителя";

        /// <summary>
        /// Two children and one alleged parent, Двое детей и один предполагаемый родитель
        /// </summary>
        public static string r_child_child_alleged { get; set; } = "Двое детей и один предполагаемый родитель";

        /// <summary>
        /// Two children and two alleged parents, Двое детей и два предполагаемых родителя
        /// </summary>
        public static string r_child_child_alleged_alleged { get; set; } = "Двое детей и два предполагаемых родителя";

        /// <summary>
        /// Three children and one alleged parent, Трое детей и один предполагаемый родитель
        /// </summary>
        public static string r_child_child_child_alleged { get; set; } = "Трое детей и один предполагаемый родитель";

        /// <summary>
        /// Three children and two alleged parents, Трое детей и два предполагаемых родителя
        /// </summary>
        public static string r_child_child_child_alleged_alleged { get; set; } = "Трое детей и два предполагаемых родителя";

        /// <summary>
        /// Tree children, one known and one alleged parent, Трое детей, один известный и один предполагаемый родитель
        /// </summary>
        public static string r_child_child_child_known_alleged { get; set; } = "Трое детей, один известный и один предполагаемый родитель";

        /// <summary>
        /// Two children, one known and one alleged parent, Двое детей, один известный и один предполагаемый родитель
        /// </summary>
        public static string r_child_child_known_alleged { get; set; } = "Двое детей, один известный и один предполагаемый родитель";

        /// <summary>
        /// The child, the grandmother (grandfather) and the verified parent of the child, Ребенок, бабушка (дедушка) и проверяемый родитель ребенка
        /// </summary>
        public static string r_child_grand_verifed { get; set; } = "Ребенок, бабушка (дедушка) и проверяемый родитель ребенка";

        /// <summary>
        /// Child, one known and one alleged parent, Ребенок, один известный и один предполагаемый родитель
        /// </summary>
        public static string r_child_known_alleged { get; set; } = "Ребенок, один известный и один предполагаемый родитель";

        /// <summary>
        /// A child, one known parent, a grandparent and a verifiable parent of a child, Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка
        /// </summary>
        public static string r_child_known_grand_verified { get; set; } = "Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка";

        /// <summary>
        /// Direct hypothesis P (R), Прямая гипотеза P (R)
        /// </summary>
        public static string r_direct_hypothesis { get; set; } = "Прямая гипотеза P (R)";

        /// <summary>
        /// Faces, Лица
        /// </summary>
        public static string r_faces { get; set; } = "Лица";

        /// <summary>
        /// Grandmother/Grandfather, Бабушка/Дедушка
        /// </summary>
        public static string r_grandparent_name { get; set; } = "Бабушка/Дедушка";

        /// <summary>
        /// Known parent, Известный родитель
        /// </summary>
        public static string r_known_parent_name { get; set; } = "Известный родитель";

        /// <summary>
        /// The genotype of the alleged parent must contain alleles of each of the children, Генотип предполагаемого родителя должен содержать аллели каждого из детей
        /// </summary>
        public static string r_list_allele_error_1 { get; set; } = "Генотип предполагаемого родителя должен содержать аллели каждого из детей";

        /// <summary>
        /// Direct identification, Прямая идентификация
        /// </summary>
        public static string r_method_direct { get; set; } = "Прямая идентификация";

        /// <summary>
        /// LR - likelihood ratio, LR – отношение правдоподобия
        /// </summary>
        public static string r_method_option_lr { get; set; } = "LR – отношение правдоподобия";

        /// <summary>
        /// P - probability of a random match, P – вероятность случайного совпадения
        /// </summary>
        public static string r_method_option_p { get; set; } = "P – вероятность случайного совпадения";

        /// <summary>
        /// PP - probability of identity/kinship, PP – вероятность идентичности/родства
        /// </summary>
        public static string r_method_option_pp { get; set; } = "PP – вероятность идентичности/родства";

        /// <summary>
        /// The values of mutation frequencies of locuses for which data are not available are calculated by this method from the available (entered) actual frequencies, Значения частот мутаций локусов, данные для которых недоступны, рассчитываются этим методом из доступных (внесенных) фактических частот
        /// </summary>
        public static string r_mutation_avg_period { get; set; } = "Значения частот мутаций локусов, данные для которых недоступны, рассчитываются этим методом из доступных (внесенных) фактических частот";

        /// <summary>
        /// The values of mutation frequencies of loci for which data is not available are calculated as, Значения частот мутаций локусов, данные для которых недоступны, рассчитываются как
        /// </summary>
        public static string r_mutation_avg_period_1 { get; set; } = "Значения частот мутаций локусов, данные для которых недоступны, рассчитываются как";

        /// <summary>
        /// from the available (entered) actual frequencies, из доступных (внесенных) фактических частот
        /// </summary>
        public static string r_mutation_avg_period_2 { get; set; } = "из доступных (внесенных) фактических частот";

        /// <summary>
        /// Verified person, Проверяемое лицо
        /// </summary>
        public static string r_verified_name { get; set; } = "Проверяемое лицо";

        /// <summary>
        /// A child and one alleged parent (LR), Ребенок и один предполагаемый родитель (LR)
        /// </summary>
        public static string report_ca_lr { get; set; } = "Ребенок и один предполагаемый родитель (LR)";

        /// <summary>
        /// A child with a mutation and one alleged parent, Ребенок с мутацией и один предполагаемый родитель
        /// </summary>
        public static string report_ca_mutation { get; set; } = "Ребенок с мутацией и один предполагаемый родитель";

        /// <summary>
        /// A child with a mutation and two alleged parents, Ребенок с мутацией и два предполагаемых родителя
        /// </summary>
        public static string report_caa_mut { get; set; } = "Ребенок с мутацией и два предполагаемых родителя";

        /// <summary>
        /// Two children and one alleged parent (LR), Двое детей и один предполагаемый родитель (LR)
        /// </summary>
        public static string report_cca_lr { get; set; } = "Двое детей и один предполагаемый родитель (LR)";

        /// <summary>
        /// Three children and one alleged parent (LR), Трое детей и один предполагаемый родитель (LR)
        /// </summary>
        public static string report_ccca_lr { get; set; } = "Трое детей и один предполагаемый родитель (LR)";

        /// <summary>
        /// A child with a mutation by a known parent, one known and one alleged parent, Ребенок с мутацией по известному родителю,  один известный и один предполагаемый родитель
        /// </summary>
        public static string report_cka_mut { get; set; } = "Ребенок с мутацией по известному родителю,  один известный и один предполагаемый родитель";

        /// <summary>
        /// A child with a mutation by a alleged parent, one known and one presumed parent, Ребенок с мутацией по предполагаемому родителю, один известный и один предполагаемый родитель
        /// </summary>
        public static string report_cka_mut1 { get; set; } = "Ребенок с мутацией по предполагаемому родителю, один известный и один предполагаемый родитель";

        /// <summary>
        /// Calculation is impossible - more than 3 mismatched alleles, Расчет невозможен - более 3 несовпадающих аллелей
        /// </summary>
        public static string researcherror_allelenotmarched { get; set; } = "Расчет невозможен - более 3 несовпадающих аллелей";

        /// <summary>
        /// Manual input, Ручной ввод:
        /// </summary>
        public static string selected_allele_manual_inptut { get; set; } = "Ручной ввод:";

        /// <summary>
        /// A blend of 2 persons (2 alleged persons) (LR), Смесь 2-х лиц (2 предполагаемых лица) (LR)
        /// </summary>
        public static string settings_temp_blend_aa_lr { get; set; } = "Смесь 2-х лиц (2 предполагаемых лица) (LR)";

        /// <summary>
        /// A blend of 2 persons (2 alleged persons) (P), Смесь 2-х лиц (2 предполагаемых лица) (P)
        /// </summary>
        public static string settings_temp_blend_aa_p { get; set; } = "Смесь 2-х лиц (2 предполагаемых лица) (P)";

        /// <summary>
        /// A blend of 3 persons (3 alleged persons) (LR), Смесь 3-х лиц (3 предполагаемых лица) (LR)
        /// </summary>
        public static string settings_temp_blend_aaa_lr { get; set; } = "Смесь 3-х лиц (3 предполагаемых лица) (LR)";

        /// <summary>
        /// A blend of 3 persons (3 alleged persons) (P), Смесь 3-х лиц (3 предполагаемых лица) (P)
        /// </summary>
        public static string settings_temp_blend_aaa_p { get; set; } = "Смесь 3-х лиц (3 предполагаемых лица) (P)";

        /// <summary>
        /// A blend of 3 persons (2 assumed + 1 unknown) (LR), Смесь 3-х лиц (2 предполагаемых + 1 неизвестное) (LR)
        /// </summary>
        public static string settings_temp_blend_aau_lr { get; set; } = "Смесь 3-х лиц (2 предполагаемых + 1 неизвестное) (LR)";

        /// <summary>
        /// A blend of 3 persons (2 assumed + 1 unknown) (P), Смесь 3-х лиц (2 предполагаемых + 1 неизвестное) (P)
        /// </summary>
        public static string settings_temp_blend_aau_p { get; set; } = "Смесь 3-х лиц (2 предполагаемых + 1 неизвестное) (P)";

        /// <summary>
        /// A blend of two persons (one known and one alleged persons) (LR), Смесь 2-х лиц (1 предполагаемое + 1 неизвестное) (LR)
        /// </summary>
        public static string settings_temp_blend_au_lr { get; set; } = "Смесь 2-х лиц (1 предполагаемое + 1 неизвестное) (LR)";

        /// <summary>
        /// A blend of two persons (one known and one alleged persons) (P), Смесь 2-х лиц (1 предполагаемое + 1 неизвестное) (P)
        /// </summary>
        public static string settings_temp_blend_au_p { get; set; } = "Смесь 2-х лиц (1 предполагаемое + 1 неизвестное) (P)";

        /// <summary>
        /// A blend of 3 persons (1 presumed + 2 unknown) (LR), Смесь 3-х лиц (1 предполагаемое + 2 неизвестных) (LR)
        /// </summary>
        public static string settings_temp_blend_auu_lr { get; set; } = "Смесь 3-х лиц (1 предполагаемое + 2 неизвестных) (LR)";

        /// <summary>
        /// A blend of 3 persons (1 presumed + 2 unknown) (P), Смесь 3-х лиц (1 предполагаемое + 2 неизвестных) (P)
        /// </summary>
        public static string settings_temp_blend_auu_p { get; set; } = "Смесь 3-х лиц (1 предполагаемое + 2 неизвестных) (P)";

        /// <summary>
        /// A blend of two persons (one known and one alleged persons) (LR), Смесь 2-х лиц (одно известное и одно предполагаемое лицо) (LR)
        /// </summary>
        public static string settings_temp_blend_ka_lr { get; set; } = "Смесь 2-х лиц (одно известное и одно предполагаемое лицо) (LR)";

        /// <summary>
        /// A blend of two persons (one known and one alleged persons) (P), Смесь 2-х лиц (одно известное и одно предполагаемое лицо) (P)
        /// </summary>
        public static string settings_temp_blend_ka_p { get; set; } = "Смесь 2-х лиц (одно известное и одно предполагаемое лицо) (P)";

        /// <summary>
        /// A mixture of 3 persons (1 known + 2 assumed) (LR), Смесь 3-х лиц (1 известное + 2 предполагаемых) (LR)
        /// </summary>
        public static string settings_temp_blend_kaa_lr { get; set; } = "Смесь 3-х лиц (1 известное + 2 предполагаемых) (LR)";

        /// <summary>
        /// A mixture of 3 persons (1 known + 2 assumed) (P), Смесь 3-х лиц (1 известное + 2 предполагаемых) (P)
        /// </summary>
        public static string settings_temp_blend_kaa_p { get; set; } = "Смесь 3-х лиц (1 известное + 2 предполагаемых) (P)";

        /// <summary>
        /// A blend of 3 persons (1 known + 1 assumed + 1 unknown) (LR), Смесь 3-х лиц (1 известное + 1 предполагаемое + 1 неизвестное) (LR)
        /// </summary>
        public static string settings_temp_blend_kau_lr { get; set; } = "Смесь 3-х лиц (1 известное + 1 предполагаемое + 1 неизвестное) (LR)";

        /// <summary>
        /// A blend of 3 persons (1 known + 1 assumed + 1 unknown) (P), Смесь 3-х лиц (1 известное + 1 предполагаемое + 1 неизвестное) (P)
        /// </summary>
        public static string settings_temp_blend_kau_p { get; set; } = "Смесь 3-х лиц (1 известное + 1 предполагаемое + 1 неизвестное) (P)";

        /// <summary>
        /// Blends, Смеси
        /// </summary>
        public static string settings_temp_blends { get; set; } = "Смеси";

        /// <summary>
        /// 2 persons, 2х Лиц
        /// </summary>
        public static string settings_temp_blends2x { get; set; } = "2х Лиц";

        /// <summary>
        /// 3 persons, 3х Лиц
        /// </summary>
        public static string settings_temp_blends3x { get; set; } = "3х Лиц";

        /// <summary>
        /// 2DNA, 2ДНК
        /// </summary>
        public static string settings_temp_card_dna { get; set; } = "2ДНК";

        /// <summary>
        /// IK-2, ИК-2
        /// </summary>
        public static string settings_temp_card_ik2 { get; set; } = "ИК-2";

        /// <summary>
        /// IKL, ИКЛ
        /// </summary>
        public static string settings_temp_card_ikl { get; set; } = "ИКЛ";

        /// <summary>
        /// Information cards, Информационные карты
        /// </summary>
        public static string settings_temp_cards { get; set; } = "Информационные карты";

        /// <summary>
        /// Direct identification, Прямая идентификация
        /// </summary>
        public static string settings_temp_direct { get; set; } = "Прямая идентификация";

        /// <summary>
        /// Kinship, Родство
        /// </summary>
        public static string settings_temp_relative { get; set; } = "Родство";

        /// <summary>
        /// Child and one alleged parent (LR), Ребенок и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_ca_lr { get; set; } = "Ребенок и один предполагаемый родитель (LR)";

        /// <summary>
        /// A child with a mutation and one alleged parent (LR), Ребенок с мутацией и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_ca_mut_lr { get; set; } = "Ребенок с мутацией и один предполагаемый родитель (LR)";

        /// <summary>
        /// Child and one alleged parent (P), Ребенок и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_ca_p { get; set; } = "Ребенок и один предполагаемый родитель (P)";

        /// <summary>
        /// Child and one alleged parent (PP), Ребенок и один предполагаемый родитель (PP)
        /// </summary>
        public static string settings_temp_relative_ca_pp { get; set; } = "Ребенок и один предполагаемый родитель (PP)";

        /// <summary>
        /// 2 alleged, 2 Предполагаемых
        /// </summary>
        public static string settings_temp_relative_caa { get; set; } = "2 Предполагаемых";

        /// <summary>
        /// A child and two aleged ​parents (LR), Ребенок и два предполагаемых родителя (LR)
        /// </summary>
        public static string settings_temp_relative_caa_lr { get; set; } = "Ребенок и два предполагаемых родителя (LR)";

        /// <summary>
        /// A child with a mutation and two alleged parents (LR), Ребенок с мутацией и два предполагаемых родителя (LR)
        /// </summary>
        public static string settings_temp_relative_caa_mut_lr { get; set; } = "Ребенок с мутацией и два предполагаемых родителя (LR)";

        /// <summary>
        /// A child and two aleged ​parents (P), Ребенок и два предполагаемых родителя (P)
        /// </summary>
        public static string settings_temp_relative_caa_p { get; set; } = "Ребенок и два предполагаемых родителя (P)";

        /// <summary>
        /// A child and two aleged ​parents (PP), Ребенок и два предполагаемых родителя (PP)
        /// </summary>
        public static string settings_temp_relative_caa_pp { get; set; } = "Ребенок и два предполагаемых родителя (PP)";

        /// <summary>
        /// The person being checked, the alleged parent and the alleged grandparent (LR), Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR)
        /// </summary>
        public static string settings_temp_relative_cap_lr { get; set; } = "Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR)";

        /// <summary>
        /// The person being checked, the alleged parent and the alleged grandparents (LR), Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR)
        /// </summary>
        public static string settings_temp_relative_capp_lr { get; set; } = "Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR)";

        /// <summary>
        /// The person being checked, the alleged parent and one alleged brother (sister) (LR), Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра) (LR)
        /// </summary>
        public static string settings_temp_relative_cas_lr { get; set; } = "Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра) (LR)";

        /// <summary>
        /// Two children and one alleged parent (LR), Двое детей и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_cca_lr { get; set; } = "Двое детей и один предполагаемый родитель (LR)";

        /// <summary>
        /// Two children and one alleged parent (P), Двое детей и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_cca_p { get; set; } = "Двое детей и один предполагаемый родитель (P)";

        /// <summary>
        /// Two children and two aleged parents (P), Двое детей и два предполагаемых родителя (P)
        /// </summary>
        public static string settings_temp_relative_ccaa_p { get; set; } = "Двое детей и два предполагаемых родителя (P)";

        /// <summary>
        /// Three children and one alleged parent (LR), Трое детей и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_ccca_lr { get; set; } = "Трое детей и один предполагаемый родитель (LR)";

        /// <summary>
        /// Three children and one alleged parent (P), Трое детей и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_ccca_p { get; set; } = "Трое детей и один предполагаемый родитель (P)";

        /// <summary>
        /// Three children and two prospective parents (P), Трое детей и два предполагаемых родителя (P)
        /// </summary>
        public static string settings_temp_relative_cccaa_p { get; set; } = "Трое детей и два предполагаемых родителя (P)";

        /// <summary>
        /// Three children, one known and one alerted parent (P), Трое детей, один известный и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_cccka_p { get; set; } = "Трое детей, один известный и один предполагаемый родитель (P)";

        /// <summary>
        /// Two children, one known and one alerted parent (P), Двое детей, один известный и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_ccka_p { get; set; } = "Двое детей, один известный и один предполагаемый родитель (P)";

        /// <summary>
        /// Known and alleged, Известный и предполагаемый
        /// </summary>
        public static string settings_temp_relative_cka { get; set; } = "Известный и предполагаемый";

        /// <summary>
        /// Child with mutation (by aleged parent), one known and one aleged parent (LR), Ребенок с мутацией (по предполагаемому родителю), один известный и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_cka_mut_a_lr { get; set; } = "Ребенок с мутацией (по предполагаемому родителю), один известный и один предполагаемый родитель (LR)";

        /// <summary>
        /// A child with a mutation (by known parent), one known and one aleged parent (LR), Ребенок с мутацией (по известному родителю), один известный и один предполагаемый родитель (LR)
        /// </summary>
        public static string settings_temp_relative_cka_mut_k_lr { get; set; } = "Ребенок с мутацией (по известному родителю), один известный и один предполагаемый родитель (LR)";

        /// <summary>
        /// Child, one known and one alleged parent (P), Ребенок, один известный и один предполагаемый родитель (P)
        /// </summary>
        public static string settings_temp_relative_cka_p { get; set; } = "Ребенок, один известный и один предполагаемый родитель (P)";

        /// <summary>
        /// A child, one known parent, a grandparent and a verifiable parent of a child (P), Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка (P)
        /// </summary>
        public static string settings_temp_relative_ckpa_p { get; set; } = "Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка (P)";

        /// <summary>
        /// The person being checked and the alleged grandparent (LR), Проверяемое лицо и предполагаемая бабушка (дедушка) (LR)
        /// </summary>
        public static string settings_temp_relative_cp_lr { get; set; } = "Проверяемое лицо и предполагаемая бабушка (дедушка) (LR)";

        /// <summary>
        /// The child, the grandparent and the verifiable parent of the child (P), Ребенок, бабушка (дедушка) и проверяемый родитель ребенка (P)
        /// </summary>
        public static string settings_temp_relative_cpa_p { get; set; } = "Ребенок, бабушка (дедушка) и проверяемый родитель ребенка (P)";

        /// <summary>
        /// The person being checked, the alleged grandparents (LR), Проверяемое лицо, предполагаемые бабушка и дедушка (LR)
        /// </summary>
        public static string settings_temp_relative_cpp_lr { get; set; } = "Проверяемое лицо, предполагаемые бабушка и дедушка (LR)";

        /// <summary>
        /// The person being checked and one alleged brother (sister) (LR), Проверяемое лицо и один предполагаемый брат (сестра) (LR)
        /// </summary>
        public static string settings_temp_relative_cs_lr { get; set; } = "Проверяемое лицо и один предполагаемый брат (сестра) (LR)";

        /// <summary>
        /// The person being checked and two alleged brothers (sisters) (LR), Проверяемое лицо и два предполагаемых брата (сестры) (LR)
        /// </summary>
        public static string settings_temp_relative_css_lr { get; set; } = "Проверяемое лицо и два предполагаемых брата (сестры) (LR)";

        /// <summary>
        /// Direct Identification (LR), Прямая идентификация (LR)
        /// </summary>
        public static string settings_temp_relative_d_lr { get; set; } = "Прямая идентификация (LR)";

        /// <summary>
        /// Direct Identification (P), Прямая идентификация (P)
        /// </summary>
        public static string settings_temp_relative_d_p { get; set; } = "Прямая идентификация (P)";

        /// <summary>
        /// Direct Identification (PP), Прямая идентификация (PP)
        /// </summary>
        public static string settings_temp_relative_d_pp { get; set; } = "Прямая идентификация (PP)";

        /// <summary>
        /// 1 alleged, 1 Предполагаемый
        /// </summary>
        public static string settings_temp_relative_сa { get; set; } = "1 Предполагаемый";

        /// <summary>
        /// Report templates, Шаблоны отчетов
        /// </summary>
        public static string settings_temp_tempname { get; set; } = "Шаблоны отчетов";

        /// <summary>
        /// Add synonym, Создать синоним
        /// </summary>
        public static string synonym_add { get; set; } = "Создать синоним";

        /// <summary>
        /// Delete synonym, Удалить синоним
        /// </summary>
        public static string synonym_del { get; set; } = "Удалить синоним";

        /// <summary>
        /// Edit synonym, Редактировать синоним
        /// </summary>
        public static string synonym_edit { get; set; } = "Редактировать синоним";

        /// <summary>
        /// Synonyms, Синонимы
        /// </summary>
        public static string synonym_name { get; set; } = "Синонимы";

        /// <summary>
        /// Close, Закрыть
        /// </summary>
        public static string win_close { get; set; } = "Закрыть";

        /// <summary>
        /// Message, Сообщение
        /// </summary>
        public static string win_error_wnd_caption { get; set; } = "Сообщение";

        /// <summary>
        /// Help, Помощь
        /// </summary>
        public static string win_help { get; set; } = "Помощь";

        /// <summary>
        /// Maximize, На весь экран
        /// </summary>
        public static string win_max { get; set; } = "На весь экран";

        /// <summary>
        /// Minimize, Свернуть
        /// </summary>
        public static string win_min { get; set; } = "Свернуть";

        /// <summary>
        /// LiteGL, LiteGL
        /// </summary>
        public static string win_name { get; set; } = "LiteGL";

        /// <summary>
        /// Restore, Восстановить
        /// </summary>
        public static string win_normal { get; set; } = "Восстановить";

        /// <summary>
        /// The export of the population is completed. File saved by path: ''{0}'', Экспорт популяции завершен. Файл сохранен по пути: ''{0}''
        /// </summary>
        public static string message_export_population { get; set; } = "Экспорт популяции завершен. Файл сохранен по пути: ''{0}''";

        /// <summary>
        /// Create control/excpert, Создать контроль/эксперт
        /// </summary>
        public static string project_to_control { get; set; } = "Создать контроль/эксперт";

        /// <summary>
        /// Load cards, Загрузить карты
        /// </summary>
        public static string export_card_load { get; set; } = "Загрузить карты";

        /// <summary>
        /// The allele {1} must be present at the locus {0} of the intended parent, В локусе {0}  предполагаемого родителя должен присутствовать аллель {1}
        /// </summary>
        public static string method_cgv_error_1 { get; set; } = "В локусе {0}  предполагаемого родителя должен присутствовать аллель {1}";

        /// <summary>
        /// The locus "{0}" of the intended parent must contain alleles "{1}" and "{2}", Локус ''{0}'' предполагаемого родителя должен содержать аллели ''{1}'' и ''{2}''
        /// </summary>
        public static string method_cgv_error_2 { get; set; } = "Локус ''{0}'' предполагаемого родителя должен содержать аллели ''{1}'' и ''{2}''";

        /// <summary>
        /// Alleles "{1}" or "{2}" must be present at the "{0}" locus of the intended parent, В локусе ''{0}'' предполагаемого родителя должны присутствовать аллели ''{1}'' или ''{2}''
        /// </summary>
        public static string method_cgv_error_3 { get; set; } = "В локусе ''{0}'' предполагаемого родителя должны присутствовать аллели ''{1}'' или ''{2}''";

        /// <summary>
        /// The locus "{0}" cannot be calculated for the presented genotypes, Локус ''{0}'', не может быть расчитан для представленных генотипов
        /// </summary>
        public static string method_cgv_error_4 { get; set; } = "Локус ''{0}'', не может быть расчитан для представленных генотипов";

        /// <summary>
        /// The locus "{0}" of the intended parent must consist of alleles "{1}", Локус ''{0}'' предполагаемого родителя должен состоять из аллелей ''{1}''
        /// </summary>
        public static string method_cgv_error_5 { get; set; } = "Локус ''{0}'' предполагаемого родителя должен состоять из аллелей ''{1}''";

        /// <summary>
        /// The locus {0} of the intended parent must contain the allele {1} or its genotype must be equal to {2}, Локус {0} предполагаемого родителя должен содержать аллель {1} или генотип его должен быть равен {2}
        /// </summary>
        public static string method_cgv_error_6 { get; set; } = "Локус {0} предполагаемого родителя должен содержать аллель {1} или генотип его должен быть равен {2}";

        /// <summary>
        /// File {0} is not recognized., Файл {0} не распознан.
        /// </summary>
        public static string message_profilies_from_file { get; set; } = "Файл {0} не распознан.";

        /// <summary>
        /// Profiles {0} were not loaded because they do not contain type information., Профили {0} не были загружены, поскольку не содержат информацию о типе.
        /// </summary>
        public static string message_profilies_non_loaded_export { get; set; } = "Профили {0} не были загружены, поскольку не содержат информацию о типе.";

        /// <summary>
        /// Loaded files {0}, Загружаемые файлы {0}
        /// </summary>
        public static string win_open_files_filter { get; set; } = "Загружаемые файлы {0}";

        /// <summary>
        /// | All files (*.*) | *.*, | Все файлы (*.*) | *.*
        /// </summary>
        public static string win_open_files_filter_all { get; set; } = "| Все файлы (*.*) | *.*";

        /// <summary>
        /// Profiles {0} will not be unloaded because they do not contain type information., Профили {0} не будут выгружены, поскольку не содержат информацию о типе.
        /// </summary>
        public static string profile_not_all_files_import { get; set; } = "Профили {0} не будут выгружены, поскольку не содержат информацию о типе.";

        /// <summary>
        /// There are no profiles to upload to a file, Нет профилей для выгрузки в файл
        /// </summary>
        public static string profile_not_loaded_profiles { get; set; } = "Нет профилей для выгрузки в файл";

        /// <summary>
        ///  (not saved),  (не сохранен)
        /// </summary>
        public static string profile_not_saved_profile { get; set; } = " (не сохранен)";

        /// <summary>
        ///  (kinship index),  (индекс родства)
        /// </summary>
        public static string r_kinship_index { get; set; } = " (индекс родства)";

        /// <summary>
        ///   (frequency multiplication),  (произведение частот)
        /// </summary>
        public static string r_frequency_multiplication { get; set; } = " (произведение частот)";

        /// <summary>
        ///  (probability of identity, %),  (вероянтность родства, %)
        /// </summary>
        public static string r_probability_of_identity { get; set; } = " (вероянтность родства, %)";

        /// <summary>
        ///  (paternity index),  (индекс отцовства)
        /// </summary>
        public static string r_paternity_index { get; set; } = " (индекс отцовства)";

        /// <summary>
        ///  (probability of paternity %),  (вероятность отцовства %)
        /// </summary>
        public static string r_probability_of_paternity { get; set; } = " (вероятность отцовства %)";

        /// <summary>
        /// none, нет
        /// </summary>
        public static string main_no { get; set; } = "нет";

    }
}
