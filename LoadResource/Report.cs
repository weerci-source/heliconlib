using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using Office = Microsoft.Office.Interop.Excel;

namespace LoadResource
{
    public class Report
    {
        public static List<ResRow> FromExcel(string FullFileName)
        {
            List<ResRow> res = new List<ResRow>();
            Office.Application app = new Office.Application();
            try
            {
                Office.Workbook workbook = app.Workbooks.Open(FullFileName);
                Office.Worksheet worksheet = workbook.Sheets[1];
                //Office.Range range = worksheet.UsedRange;
                Office.Range range = worksheet.get_Range("A1", System.Type.Missing).CurrentRegion;

                object[,] data = range.Value2;

                int rCnt = range.Rows.Count;
                int cCnt = range.Columns.Count;

                // The first row, start with seccond column contains the names of the tables
                List<string> headers = new List<string>();
                for (int i = 2; i <= cCnt; i++)
                {
                    headers.Add(data[1, i].ToString());
                }

                for (int i = 2; i <= rCnt; i++)
                {
                    res.Add(new ResRow { Name = ToStr(data, i, 1) });
                    for (int j = 0; j < headers.Count; j++)
                        res[res.Count - 1].Value.Add(headers[j].ToUpper(), ToStr(data, i, j + 2));
                }

                app.Quit();
            }
            catch (Exception e)
            {
                app.Quit();
                Console.WriteLine(e.Message);
            }
            return res;
        }

        /// <summary>
        /// The properties of the Res.cs class are formed, based on data from an Excel file
        /// </summary>
        /// <param name="fileResource"></param>
        public static void ChangeFileRes(string fileResource, List<ResRow> fromExcel)
        {
            string[] inRes = File.ReadAllLines(fileResource);

            List<string> outRes = new List<string>();

            foreach (string item in inRes)
                if (item.Trim() == "// End of the permanent part of the file")
                {
                    outRes.Add(item);
                    break;
                }
                else
                    outRes.Add(item);

            foreach (ResRow item in fromExcel)
            {
                outRes.Add("");
                outRes.Add("        /// <summary>");
                outRes.Add($"        /// {item.Value.Values.Aggregate((n, next) => n + ", " + next)}");
                outRes.Add($"        /// </summary>");
                outRes.Add($"        public static string {item.Name} {{ get; set; }} = \"{item.Value["RUSSIA"]}\";");
            }
            
            outRes.Add($"");
            outRes.Add("    }");
            outRes.Add("}");

            File.WriteAllLines(fileResource, outRes);
        }

        static string ToEng(string s)
        {
            return s == "" ? ResRow.ENG : s;
        }

        static string ToStr(object[,] data, int i, int j)
        {
            return data[i, j] == null ? "" : data[i, j].ToString();
        }

        /// <summary>
        /// Get List of ResRow from db
        /// </summary>
        /// <returns>List of ResRow</returns>
        public static List<ResRow> FromDb(SQLiteConnection connection)
        {
            List<ResRow> res = new List<ResRow>();

            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                List<string> langs = new List<string>();
                cmd.CommandText = "SELECT name FROM sqlite_master where type = 'table' and substr(name, 1,3) = 'LG_'";
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        langs.Add($"SELECT name, value, '{r[0].ToString()}' from {r[0].ToString()} union ");
                    int cntSymbol = langs[langs.Count - 1].Length;
                    langs[langs.Count - 1] = langs[langs.Count - 1].Substring(0, cntSymbol - 6);
                    langs.Add(" order by name");
                }

                cmd.CommandText = langs.Aggregate((n, next) => n + next);
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        return res;

                    string name = r[0].ToString();
                    res.Add(new ResRow { Name = name });
                    res[res.Count - 1].Value.Add(r[2].ToString().ToUpper().Substring(3), r[1].ToString());

                    while (r.Read())
                    {
                        if (name != r[0].ToString())
                        {
                            name = r[0].ToString();
                            res.Add(new ResRow { Name = name });
                        }
                        res[res.Count - 1].Value.Add(r[2].ToString().ToUpper().Substring(3), r[1].ToString());
                    }
                }
            }
            return res;
        }

    }
}

