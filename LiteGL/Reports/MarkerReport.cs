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

        /// <summary>
        /// Saves the report in Excel according to the specified template
        /// </summary>
        /// <param name="lst">List of profiles</param>
        /// <param name="templateName">Excel tamplate name</param>
        /// <param name="pathFolder">The directory where the final Excel files will be saved</param>
        public static void ToGeneMarkerExcel(string pathFolder, List<Profile> ikls, List<Profile> dnas, List<Profile> ik2s)
        {
            Application _Excel;
            Workbook _Book;
            Range _Range;
            Excel._Worksheet _Sheet;
            int i, j;

            object misValue = System.Reflection.Missing.Value;
            _Excel = new Application { Visible = false };

            try
            {
                if (ikls != null && ikls.Count > 0)
                {
                    ReportTemplates.SaveExcelTemplateToFile(Settings.Item(NC.template_ikl));
                    _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                    foreach (Profile ikl in ikls)
                    {

                    }
                }
                if (dnas != null && dnas.Count > 0)
                {
                    ReportTemplates.SaveExcelTemplateToFile(Settings.ToExcel(NC.template_dnk));
                    _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                    _Sheet = (_Worksheet)_Book.Worksheets.get_Item(1);
                    RangeExcel rangeDna = Fb.Dictionary.GetRangeForCard();

                    foreach (Profile dna in dnas)
                    {
                        i = j = 0;
                        foreach (var locus in dna.Locuses.LocusOrderEx())
                        {
                            _Range = _Sheet.get_Range(rangeDna.LocusesList[i], misValue);
                            _Range.set_Value(misValue, locus.Name);
                            IEnumerable<Allele> allelies = locus.Allelies.OrderBy(n => n.Ord);
                            if (allelies.Count() == 0)
                            {
                                _Range = _Sheet.get_Range(rangeDna.AlleliesList[j], misValue);
                                _Range.set_Value(misValue, "");
                                j++;
                                _Range = _Sheet.get_Range(rangeDna.AlleliesList[j], misValue);
                                _Range.set_Value(misValue, "");
                                j++;
                            } else
                            foreach (var allele in allelies)
                            {
                                _Range = _Sheet.get_Range(rangeDna.AlleliesList[j], misValue);
                                _Range.set_Value(misValue, allele.Name);
                                j++;
                                if (locus.Allelies.Count == 1) // Удваиваем гомозиготную аллель
                                {
                                    _Range = _Sheet.get_Range(rangeDna.AlleliesList[j], misValue);
                                    _Range.set_Value(misValue, allele.Name);
                                    j++;
                                }
                            }
                            i++;
                        }
                        _Book.SaveAs($@"{pathFolder}{dna.Name}_{DateTime.Now:ddMMyyhhmm}", XlFileFormat.xlWorkbookNormal);
                    }
                }
                if (ik2s != null && ik2s.Count > 0)
                {
                    ReportTemplates.SaveExcelTemplateToFile(Settings.Item(NC.template_ik2));
                    _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                }

                _Excel.Quit();

            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e, ReportException.not_find_excel_error);
            }

        }

        /// <summary>
        /// Exporting a file in the Game Maker compatibility format
        /// </summary>
        public static void ToGeneMarkerFile(List<Profile> list, string fileName)
        {
            StringBuilder sb = new StringBuilder("Sample Name\tMarker\tAllele#1\tAllele#2\tAllele#3\tAllele#4\tAllele#5\tAllele#6\tAllele#7\tAllele#8\r\n");
            foreach (Profile profile in list.ProfileOrder())
            {
                foreach (Locus locus in profile.Locuses.LocusOrderEx())
                {
                    sb.Append($"{profile.Name}\t{locus.Name}");
                    for (int i = 0; i < 8; i++)
                        sb.Append("\t" + locus.Allelies.OrderBy(n=>n.Ord).Select(n => n.Name).ElementAtOrDefault(i));
                    sb.Append("\r\n");
                }
            }
            File.WriteAllText(fileName, sb.ToString(), Encoding.Default);
        }
    }
}
