using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadResource
{
    /// <summary>
    /// The string of table resource
    /// </summary>
    public class ResRow
    {
        public const string ENG = "ENGLAND";
        private string _Name;
        /// <summary>
        /// Identification the resource (for example - win_close)
        /// </summary>
        public string Name { get => _Name; set { _Name = value.ToLower(); } }
        /// <summary>
        /// Dictionary of resources. Key - tableName, Values - text of resource
        /// </summary>
        public Dictionary<string, string> Value { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// Compared the row with rows from other rows set.
        /// If not equal return sql query for update db
        /// </summary>
        /// <param name="row">Compared row</param>
        /// <param name="rows">Set of rows</param>
        /// <returns>Sql query</returns>
        public static List<string> Sql(ResRow row, List<ResRow> rows)
        {
            List<string> res = new List<string>();

            IEnumerable<ResRow> resRow = rows.Where(n => n.Name == row.Name);

            // If row not exist in rows
            if (resRow.Count() == 0)
                foreach (string item in row.Value.Keys)
                    res.Add($"insert into LG_{item} ('NAME', 'VALUE') values ('{row.Name}','{row.Value[item]}');");
            else
                foreach (string item in row.Value.Keys)
                {
                    ResRow curr = resRow.ElementAt(0);
                    try
                    {
                        string val = curr.Value[item];
                        if (row.Value[item] != val)
                            res.Add($"update LG_{item} set value = '{row.Value[item]}' where name = '{row.Name}';");
                    }
                    catch (Exception)
                    {
                        res.Add($"insert into LG_{item}('name', 'value') values ('{row.Name}','{row.Value[item]}');");
                    }
                }


            return res;
        }
    }
}
