using System.Collections.Generic;
using System.Data.SQLite;

namespace LiteGL.CommonSet
{
    /// <summary>
    /// A class for extracting localized strings from a database
    /// The class is formed automatically, starting from the line "// End of the permanent part of the file", so you can not change the location of the lines up to this value
    /// </summary>
    public static class PluggersRes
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
                        $"select e.name, case when f.value is null then e.value else f.value end value  from LG_ENGLAND e left join LG_{getLang(Common.Settings.Lang)} f on f.name = e.name ";
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            _Dic.Add(r[0].ToString().ToLower(), r[1].ToString());
                    }
                    foreach (var prop in typeof(PluggersRes).GetProperties())
                        prop.SetValue(null, _Dic[prop.Name]);
                }
            }
        }

        private static string getLang(int idLang)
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
        /// A mixture of 2 persons: two alleged persons, Смесь 2-х лиц: два предполагаемх лица
        /// </summary>
        public static string blend_two_alleged_persons { get; set; } = "Смесь 2-х лиц: два предполагаемх лица";

        /// <summary>
        /// Blend, Смесь
        /// </summary>
        public static string blend_name { get; set; } = "Смесь";

        /// <summary>
        /// Persons, Лица
        /// </summary>
        public static string blend_persons { get; set; } = "Лица";

        /// <summary>
        /// First person, Первое лицо
        /// </summary>
        public static string blend_first_person { get; set; } = "Первое лицо";

        /// <summary>
        /// Second person, Второе лицо
        /// </summary>
        public static string blend_second_person { get; set; } = "Второе лицо";

        /// <summary>
        /// Third person, Третье лицо
        /// </summary>
        public static string blend_third_person { get; set; } = "Третье лицо";

        /// <summary>
        /// Allaged , Предполагаемое
        /// </summary>
        public static string blend_allaged_person { get; set; } = "Предполагаемое";

        /// <summary>
        /// A mixture of two persons: 1 known + 1 alleged, Смесь двух лиц: 1 известное + 1 предполагаемое
        /// </summary>
        public static string b_method_known_alleged { get; set; } = "Смесь двух лиц: 1 известное + 1 предполагаемое";

        /// <summary>
        /// A mixture of 2 persons: two alleged persons, Смесь 2-х лиц: два предполагаемх лица
        /// </summary>
        public static string b_method_two_alleged { get; set; } = "Смесь 2-х лиц: два предполагаемх лица";

        /// <summary>
        /// Known, Известное
        /// </summary>
        public static string blend_known_person { get; set; } = "Известное";

        /// <summary>
        /// Methods of calculation, Методы расчета
        /// </summary>
        public static string blend_methods_name { get; set; } = "Методы расчета";

    }
}
