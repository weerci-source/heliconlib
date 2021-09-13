using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadResource
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int rows = 0;

                Console.WriteLine("Get puths from setting.ini");
                string[] paths = File.ReadAllLines("setting.ini");
                string fileDb = paths[0].Split('=')[1];
                string fileExcel = paths[1].Split('=')[1];
                string fileResource = paths[2].Split('=')[1];

                Console.WriteLine("Load information from Excel file");
                List<ResRow> fromExcel = Report.FromExcel(fileExcel);

                Console.WriteLine("Overwrites the resource file");
                Report.ChangeFileRes(fileResource, fromExcel);

                Console.WriteLine("Load information from Database");
                using (SQLiteConnection Connect = new SQLiteConnection($@"Data Source={fileDb}"))
                {
                    Connect.Open();
                    List<ResRow> fromDb = Report.FromDb(Connect);

                    List<string> queries = new List<string>();
                    foreach (ResRow item in fromExcel)
                        queries.AddRange(ResRow.Sql(item, fromDb));

                    if (queries.Count > 0)
                    {
                        Console.WriteLine("Update information in res db");
                        using (SQLiteCommand cmd = new SQLiteCommand(queries.Aggregate((n, next) => n + next), Connect))
                        {
                            rows = cmd.ExecuteNonQuery();
                        }
                        Console.WriteLine($"Load resources is complit access. {rows} of row was change");
                    }
                    else
                        Console.WriteLine($"All records are up to date ");
                };
                
            }
            catch (Exception e)
            {
                Console.WriteLine("Load resources failed");
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.WriteLine("Press any key for exit.");
                Console.ReadLine();
            }
        }
    }
}
