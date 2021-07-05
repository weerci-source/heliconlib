using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using MegaC.Reports;
using Microsoft.Office.Interop.Excel;
using System;
using System.IO;
using System.Collections.Generic;
using Excel = Microsoft.Office.Interop.Excel;
using System.Text;
using System.Linq;

namespace LiteGL.Reports
{
    public class MarkerReport
    {
        private static Application _Excel;
        private static Workbook _Book;
        private readonly object misValue = System.Reflection.Missing.Value;

        public static void ToExcel(List<Profile> lst)
        {
            try
            {
                _Excel = new Application
                {
                    Visible = false
                };
                try
                {

                    for (int i = 0; i < 20; i++)
                    {
                        ReportTemplates.SaveExcelTemplateToFile(Settings.ToExcel(NC.template_dnk));
                        _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                        _Book.SaveAs($@"c:\temp\1\test{i}", XlFileFormat.xlWorkbookNormal);
                    }
                }
                catch (Exception e)
                {
                    throw new ReportException(e, ReportException.not_find_excel_error);
                }


                //_Excel.Visible = true;
                //OnTop.Excel();
                _Excel.Quit();

                //                ReportToExcel.DisconnectExcel();
            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e);
            }

        }

        /// <summary>
        /// Exporting a file in the Game Maker compatibility format
        /// </summary>
        public static void ToGeneMarkerFile(List<Profile> list, string fileName)
        {
            StringBuilder sb = new StringBuilder("Sample Name\tMarker\tAllele#1\tAllele#2\tAllele#3\tAllele#4\tAllele#5\tAllele#6\tAllele#7\tAllele#8\r\n");
            foreach (Profile profile in list)
            {
                foreach (Locus locus in profile.Locuses)
                {
                    sb.Append($"{profile.Name}\t{locus.Name}");
                    for (int i = 0; i < 8; i++)
                        sb.Append("\t"+locus.Allelies.Select(n=>n.Name).ElementAtOrDefault(i));
                    sb.Append("\r\n");
                }
            }
            File.WriteAllText(fileName, sb.ToString(), Encoding.Default);
        }
    }
}
