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
using System.Diagnostics;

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
        public static void ToGeneMarkerExcel(string pathFolder, IEnumerable<Profile> ikls, IEnumerable<Profile> dnas, IEnumerable<Profile> ik2s)
        {
            Application _Excel;

            _Excel = new Application { Visible = false };

            try
            {
                if (ikls != null && ikls.Count() > 0)
                    ToCard(pathFolder, ikls.ToList(), _Excel, NC.template_ikl);

                if (dnas != null && dnas.Count() > 0)
                    ToCard(pathFolder, dnas.ToList(), _Excel, NC.template_dnk);

                if (ik2s != null && ik2s.Count() > 0)
                    ToIk2(pathFolder, ik2s.ToList(), _Excel);

                _Excel.Quit();

            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e, ReportException.not_find_excel_error);
            }

        }

        private static void ToIk2(string pathFolder, List<Profile> ik2s, Application _Excel)
        {
            Workbook _Book;
            Range _Range;
            _Worksheet _Sheet;
            object misValue = System.Reflection.Missing.Value;

            ReportTemplates.SaveExcelTemplateToFile(Settings.ToExcel(NC.template_ik2));
            RangeExcel rangeIk2 = Fb.Dictionary.GetRangeForCard(NC.template_ik2);

            foreach (Profile ik2 in ik2s)
            {
                _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                _Sheet = (_Worksheet)_Book.Worksheets.get_Item(1);
                int indexLocus = 0;
                int j = 0;
                foreach (var locus in ik2.Locuses.LocusOrderEx())
                {
                    if (indexLocus > rangeIk2.LocusesList.Count() - 1)
                        break;

                    _Range = _Sheet.get_Range(rangeIk2.LocusesList[indexLocus], misValue);
                    _Range.set_Value(misValue, locus.Name);

                    IEnumerable<Allele> allelies = locus.Allelies.OrderBy(n => n.Ord);
                    int cnt = allelies.Count();
                    for (int k = 0; k < 6; k++)
                    {
                        _Range = _Sheet.get_Range(rangeIk2.AlleliesList[j], misValue);
                        if (k > cnt - 1)
                            _Range.set_Value(misValue, "");
                        else
                            _Range.set_Value(misValue, allelies.ElementAt(k).Name);
                        j++;
                    }
                    indexLocus++;
                }
                _Book.SaveAs($@"{pathFolder}\{ik2.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
            }

        }

        private static void ToCard(string pathFolder,  List<Profile> dnas, Application _Excel, NC nC)
        {
            Workbook _Book;
            Range _Range;
            _Worksheet _Sheet;
            object misValue = System.Reflection.Missing.Value;

            ReportTemplates.SaveExcelTemplateToFile(Settings.ToExcel(nC));
            RangeExcel rangeDna = Fb.Dictionary.GetRangeForCard(nC);

            foreach (Profile dna in dnas)
            {
                _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                _Sheet = (_Worksheet)_Book.Worksheets.get_Item(1);
                int i = 0;
                int j = 0;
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
                    }
                    else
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
                _Book.SaveAs($@"{pathFolder}\{dna.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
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
