using HLibCore.MVVM;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.Windows;

namespace HLibCore.Ordinary
{
    /// <summary>
    /// A class for extracting localized strings from a database
    /// The class is formed automatically, starting from the line "// End of the permanent part of the file", so you can not change the location of the lines up to this value
    /// </summary>
    public static class Res 
    {
        private static Dictionary<string, string> _Dic = new Dictionary<string, string>();


        public static void LoadResoruces()
        {
            using (SQLiteConnection con = new SQLiteConnection("Data Source=res.dll;"))
            {
                con.Open();
                using (SQLiteCommand cmd = con.CreateCommand())
                {
                    cmd.CommandText =
                        $"select e.name, case when f.value is null then e.value else f.value end value  from LG_ENGLAND e left join LG_{Settings.Get.Lang} f on f.name = e.name ";
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            _Dic.Add(r[0].ToString().ToLower(), r[1].ToString());
                    }
                    foreach (var prop in typeof(Res).GetProperties())
                        prop.SetValue(null, _Dic[prop.Name]);
                }
            }
        }

 // End of the permanent part of the file

        /// <summary>
        /// LiteGL, LiteGL
        /// </summary>
        public static string win_name { get; set; } = "LiteGL";

        /// <summary>
        /// Ok, Ok
        /// </summary>
        public static string button_ok { get; set; } = "Ok";

        /// <summary>
        /// Admin, Администрирование
        /// </summary>
        public static string menu_admin { get; set; } = "Администрирование";

        /// <summary>
        /// Alleles, Аллели
        /// </summary>
        public static string allele_names { get; set; } = "Аллели";

        /// <summary>
        /// Allele, Аллель
        /// </summary>
        public static string allele_name { get; set; } = "Аллель";

        /// <summary>
        /// Move up, Вверх
        /// </summary>
        public static string locus_up { get; set; } = "Вверх";

        /// <summary>
        /// Probability of mutation, Вероятность мутации
        /// </summary>
        public static string locus_dlg_mutant { get; set; } = "Вероятность мутации";

        /// <summary>
        /// Move down, Вниз
        /// </summary>
        public static string locus_down { get; set; } = "Вниз";

        /// <summary>
        /// Restore, Восстановить
        /// </summary>
        public static string win_normal { get; set; } = "Восстановить";

        /// <summary>
        /// Do you really want to delete the selected allelies?, Вы действительно хотите удалить выбранные аллели?
        /// </summary>
        public static string confirm_allele_delete { get; set; } = "Вы действительно хотите удалить выбранные аллели?";

        /// <summary>
        /// Do you really want to delete the selected locuses?, Вы действительно хотите удалить выбранные локусы?
        /// </summary>
        public static string confirm_locus_delete { get; set; } = "Вы действительно хотите удалить выбранные локусы?";

        /// <summary>
        /// Do you really want to delete the selected synonym?, Вы действительно хотите удалить выбранные синонимы?
        /// </summary>
        public static string confirm_synonym_delete { get; set; } = "Вы действительно хотите удалить выбранные синонимы?";

        /// <summary>
        /// Select all, Выбрать все
        /// </summary>
        public static string profile_check_all { get; set; } = "Выбрать все";

        /// <summary>
        /// Upload locuses to Excel, Выгрузить локусы в Excel
        /// </summary>
        public static string locus_excel { get; set; } = "Выгрузить локусы в Excel";

        /// <summary>
        /// The expression must be a number, Выражение должно быть числом
        /// </summary>
        public static string exception_not_double { get; set; } = "Выражение должно быть числом";

        /// <summary>
        /// Close, Выход
        /// </summary>
        public static string menu_close { get; set; } = "Выход";

        /// <summary>
        /// Action, Действия
        /// </summary>
        public static string menu_action { get; set; } = "Действия";

        /// <summary>
        /// To get reports, you need to install Excel, Для получения отчетности, необходимо установить Excel
        /// </summary>
        public static string exception_install_excel { get; set; } = "Для получения отчетности, необходимо установить Excel";

        /// <summary>
        /// Add control/expert, Добавить контроль/эксперта
        /// </summary>
        public static string expert_add { get; set; } = "Добавить контроль/эксперта";

        /// <summary>
        /// Load controls/experts, Загрузить контоли/экспертов
        /// </summary>
        public static string expert_load { get; set; } = "Загрузить контоли/экспертов";

        /// <summary>
        /// Load project, Загрузить проект
        /// </summary>
        public static string menu_prj_load { get; set; } = "Загрузить проект";

        /// <summary>
        /// Close, Закрыть
        /// </summary>
        public static string button_close { get; set; } = "Закрыть";

        /// <summary>
        /// Close, Закрыть
        /// </summary>
        public static string win_close { get; set; } = "Закрыть";

        /// <summary>
        /// The probability value cannot be less than 0 and greater than 1, Значение вероятности не может быть меньше 0 и больше 1
        /// </summary>
        public static string exception_freq_out_range { get; set; } = "Значение вероятности не может быть меньше 0 и больше 1";

        /// <summary>
        /// Loaded from file, Из файла
        /// </summary>
        public static string color_loaded_from_file { get; set; } = "Из файла";

        /// <summary>
        /// The synonym nameы for locusуы must be unique, Имена синонимов для локуса должны быть уникальны
        /// </summary>
        public static string message_synonym_unique { get; set; } = "Имена синонимов для локуса должны быть уникальны";

        /// <summary>
        /// Import control/experts, Импорт контролей/экспертов
        /// </summary>
        public static string expert_import { get; set; } = "Импорт контролей/экспертов";

        /// <summary>
        /// The allele name must be unique, Имя аллели должно быть уникально
        /// </summary>
        public static string message_allele_unique { get; set; } = "Имя аллели должно быть уникально";

        /// <summary>
        /// Name of locus, Имя локуса
        /// </summary>
        public static string locus_dlg_name { get; set; } = "Имя локуса";

        /// <summary>
        /// The locus name must be unique, Имя локуса должно быть уникально
        /// </summary>
        public static string message_locus_unique { get; set; } = "Имя локуса должно быть уникально";

        /// <summary>
        /// Invert the selection, Инвертировать выбор
        /// </summary>
        public static string profile_invert { get; set; } = "Инвертировать выбор";

        /// <summary>
        /// Controls, Контроли
        /// </summary>
        public static string color_controls { get; set; } = "Контроли";

        /// <summary>
        /// Controls/Experts, Контроли/Эксперты
        /// </summary>
        public static string control_experts_caption { get; set; } = "Контроли/Эксперты";

        /// <summary>
        /// Controls/Experts, Контроли/Эксперты
        /// </summary>
        public static string menu_expert { get; set; } = "Контроли/Эксперты";

        /// <summary>
        /// Control, Контроль
        /// </summary>
        public static string profile_type_control { get; set; } = "Контроль";

        /// <summary>
        /// Locuses, Локусы
        /// </summary>
        public static string locus_name { get; set; } = "Локусы";

        /// <summary>
        /// Min. frequency, Мин. частота
        /// </summary>
        public static string locus_dlg_min_freq { get; set; } = "Мин. частота";

        /// <summary>
        /// Maximize, На весь экран
        /// </summary>
        public static string win_max { get; set; } = "На весь экран";

        /// <summary>
        /// Not found the desired file structure, for a given extension, Не найдена структура, по заданному расширению
        /// </summary>
        public static string exception_ext_file_error { get; set; } = "Не найдена структура, по заданному расширению";

        /// <summary>
        /// Add allele, Новая аллель
        /// </summary>
        public static string allele_add { get; set; } = "Новая аллель";

        /// <summary>
        /// Add population, Новая популяция
        /// </summary>
        public static string population_add { get; set; } = "Новая популяция";

        /// <summary>
        /// New project, Новый проект
        /// </summary>
        public static string menu_prj_new { get; set; } = "Новый проект";

        /// <summary>
        /// About, О программе
        /// </summary>
        public static string menu_about { get; set; } = "О программе";

        /// <summary>
        /// Cancel, Отменить
        /// </summary>
        public static string button_cancel { get; set; } = "Отменить";

        /// <summary>
        /// Wrong locuses and alleles, Отсутсвующие локусы и аллели
        /// </summary>
        public static string color_wrong_locuses_allelies { get; set; } = "Отсутсвующие локусы и аллели";

        /// <summary>
        /// Help, Помощь
        /// </summary>
        public static string menu_help { get; set; } = "Помощь";

        /// <summary>
        /// Help, Помощь
        /// </summary>
        public static string win_help { get; set; } = "Помощь";

        /// <summary>
        /// Population, Популяция
        /// </summary>
        public static string population_name { get; set; } = "Популяция";

        /// <summary>
        /// Projects, Проекты
        /// </summary>
        public static string prj_name { get; set; } = "Проекты";

        /// <summary>
        /// Profiles, Профили
        /// </summary>
        public static string color_profiles { get; set; } = "Профили";

        /// <summary>
        /// Profile, Профиль
        /// </summary>
        public static string profile_type_profile { get; set; } = "Профиль";

        /// <summary>
        /// Calculation, Расчеты
        /// </summary>
        public static string menu_calc { get; set; } = "Расчеты";

        /// <summary>
        /// Edit allele, Редактировать аллель
        /// </summary>
        public static string allele_edit { get; set; } = "Редактировать аллель";

        /// <summary>
        /// Edit allele, Редактировать аллель
        /// </summary>
        public static string locus_edit_allele { get; set; } = "Редактировать аллель";

        /// <summary>
        /// Edit control/expert, Редактировать контроль/эксперта
        /// </summary>
        public static string expert_edit { get; set; } = "Редактировать контроль/эксперта";

        /// <summary>
        /// Edit locus, Редактировать локус
        /// </summary>
        public static string locus_edit { get; set; } = "Редактировать локус";

        /// <summary>
        /// Edit population, Редактировать популяцию
        /// </summary>
        public static string population_edit { get; set; } = "Редактировать популяцию";

        /// <summary>
        /// Edit synonym, Редактировать синоним
        /// </summary>
        public static string synonym_edit { get; set; } = "Редактировать синоним";

        /// <summary>
        /// Unselect all, Сбросить все
        /// </summary>
        public static string profile_unckeck_all { get; set; } = "Сбросить все";

        /// <summary>
        /// Minimize, Свернуть
        /// </summary>
        public static string win_min { get; set; } = "Свернуть";

        /// <summary>
        /// Synonyms, Синонимы
        /// </summary>
        public static string locus_synonym { get; set; } = "Синонимы";

        /// <summary>
        /// Synonyms, Синонимы
        /// </summary>
        public static string synonym_name { get; set; } = "Синонимы";

        /// <summary>
        /// Add allele, Создать аллель
        /// </summary>
        public static string locus_add_allele { get; set; } = "Создать аллель";

        /// <summary>
        /// Add locus, Создать локус
        /// </summary>
        public static string locus_add { get; set; } = "Создать локус";

        /// <summary>
        /// Add synonym, Создать синоним
        /// </summary>
        public static string synonym_add { get; set; } = "Создать синоним";

        /// <summary>
        /// Message, Сообщение
        /// </summary>
        public static string win_error_wnd_caption { get; set; } = "Сообщение";

        /// <summary>
        /// There are no messages, Сообщений нет
        /// </summary>
        public static string win_error_not_message { get; set; } = "Сообщений нет";

        /// <summary>
        /// Messages, Сообщения
        /// </summary>
        public static string messages_caption { get; set; } = "Сообщения";

        /// <summary>
        /// Save project, Сохранить проект
        /// </summary>
        public static string menu_prj_save { get; set; } = "Сохранить проект";

        /// <summary>
        /// The string must not be empty, Строка не должна быть пустой
        /// </summary>
        public static string exception_emty_string { get; set; } = "Строка не должна быть пустой";

        /// <summary>
        /// Delete allele, Удалить аллель
        /// </summary>
        public static string locus_del_allele { get; set; } = "Удалить аллель";

        /// <summary>
        /// Delete control/expert, Удалить контроль/эксперта
        /// </summary>
        public static string expert_del { get; set; } = "Удалить контроль/эксперта";

        /// <summary>
        /// Delete locus, Удалить локус
        /// </summary>
        public static string locus_del { get; set; } = "Удалить локус";

        /// <summary>
        /// Delete synonym, Удалить синоним
        /// </summary>
        public static string synonym_del { get; set; } = "Удалить синоним";

        /// <summary>
        /// Participates in calculations, Участвует в расчетах
        /// </summary>
        public static string locus_take_calc { get; set; } = "Участвует в расчетах";

        /// <summary>
        /// File, Файл
        /// </summary>
        public static string menu_file { get; set; } = "Файл";

        /// <summary>
        /// Frequency, Частота
        /// </summary>
        public static string allele_freq { get; set; } = "Частота";

        /// <summary>
        /// The frequency of occurrence cannot be greater than 1, Частота встречаемости не может быть больше 1
        /// </summary>
        public static string exception_min_freq { get; set; } = "Частота встречаемости не может быть больше 1";

        /// <summary>
        /// Expert, Эксперт
        /// </summary>
        public static string profile_type_expert { get; set; } = "Эксперт";

        /// <summary>
        /// Experts, Эксперты
        /// </summary>
        public static string color_experts { get; set; } = "Эксперты";

        /// <summary>
        /// Export control/experts, Экспорт контролей/экспертов
        /// </summary>
        public static string expert_export { get; set; } = "Экспорт контролей/экспертов";

        /// <summary>
        /// Profile, Профиль
        /// </summary>
        public static string pfrofile_name { get; set; } = "Профиль";

        /// <summary>
        /// Profiles, Профили
        /// </summary>
        public static string profile_names { get; set; } = "Профили";

        /// <summary>
        /// Select proflies, Выбрать профили
        /// </summary>
        public static string profile_select { get; set; } = "Выбрать профили";

    }
}
