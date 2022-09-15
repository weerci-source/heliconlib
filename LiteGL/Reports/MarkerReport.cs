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
        public static void ToGeneMarkerExcel(string pathFolder, IEnumerable<Profile> ikls, IEnumerable<Profile> dnas, IEnumerable<Profile> ik2s, IEnumerable<LoadedCard> loadCards)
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

                if (loadCards != null && loadCards.Count() > 0)
                    ToLoadCard(pathFolder, loadCards, _Excel);

                _Excel.Quit();

            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e, ReportException.not_find_excel_error);
            }

        }

        private static void ToLoadCard(string pathFolder, IEnumerable<LoadedCard> loadCards, Application _Excel)
        {
            Workbook _Book;
            Range _Range;
            _Worksheet _Sheet;
            object misValue = System.Reflection.Missing.Value;
            RangeExcel rangeIk2 = Fb.Dictionary.GetRangeForCard(NC.template_ik2);

            foreach (LoadedCard item in loadCards)
            {
                _Book = _Excel.Workbooks.Add(item.Path);
                _Sheet = (_Worksheet)_Book.Worksheets.get_Item(1);

                try
                {
                    if (item.CardType == CardType.none)
                        continue;

                    if (item.CardType == CardType.IK2)
                    {

                        _Range = localToIk2(_Sheet, misValue, rangeIk2, item.Profile);

                        _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateIK2Name}_{item.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
                        continue;
                    }
                    else
                    {
                        NC nC = item.CardType == CardType.DNA ? NC.template_dnk : NC.template_ikl;
                        RangeExcel rangeDna = Fb.Dictionary.GetRangeForCard(nC);

                        string name = GetName(_Sheet);

                        _Range = localToCard(pathFolder, nC, _Book, _Sheet, misValue, rangeDna, item.Profile);

                        if (nC == NC.template_dnk)
                        {
                            if (name != string.Empty)
                                _Book.SaveAs($@"{pathFolder}\{name}", XlFileFormat.xlWorkbookNormal);
                            else
                                _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateDNKName}_{item.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
                        }
                        else
                        {
                            if (name != string.Empty)
                                _Book.SaveAs($@"{pathFolder}\{name}", XlFileFormat.xlWorkbookNormal);
                            else
                                _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateIKLName}_{item.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
                        }
                    }
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }

        private static string GetName(_Worksheet _Sheet)
        {
            string surname = _Sheet.get_Range("J5").Value2;
            string name = _Sheet.get_Range("J6").Value2;
            string parentName = _Sheet.get_Range("J7").Value2;
            StringBuilder sb = new StringBuilder();
            if (surname != string.Empty)
                sb.Append(surname);
            if (name != string.Empty)
                sb.Append($"_{name[0]}");
            if (parentName != string.Empty)
                sb.Append($"_{parentName[0]}");

            return sb.ToString();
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
                _Range = localToIk2(_Sheet, misValue, rangeIk2, ik2);

                _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateIK2Name}_{ik2.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
            }

        }

        private static Range localToIk2(_Worksheet _Sheet, object misValue, RangeExcel rangeIk2, Profile ik2)
        {
            Range _Range = null;
            int indexLocus = 0;
            int j = 0;
            foreach (var locus in ik2.Locuses.LocusOrderEx())
            {
                if (indexLocus > rangeIk2.LocusesList.Count() - 1)
                    break;

                _Range = _Sheet.get_Range(rangeIk2.ProfileList[indexLocus], misValue);
                _Range.set_Value(misValue, locus.Name);

                _Range = _Sheet.get_Range(rangeIk2.LocusesList[indexLocus], misValue);
                _Range.set_Value(misValue, locus.Panel);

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

            return _Range;
        }

        private static void ToCard(string pathFolder, List<Profile> dnas, Application _Excel, NC nC)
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
                _Range = localToCard(pathFolder, nC, _Book, _Sheet, misValue, rangeDna, dna);

                if (nC == NC.template_dnk)
                    _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateDNKName}_{dna.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
                else
                    _Book.SaveAs($@"{pathFolder}\{Common.Res.TemplateIKLName}_{dna.Name}_{DateTime.Now:ddMMyyhhmmss}", XlFileFormat.xlWorkbookNormal);
            }
        }

        private static Range localToCard(string pathFolder, NC nC, Workbook _Book, _Worksheet _Sheet, object misValue, RangeExcel rangeDna, Profile dna)
        {
            Range _Range = null;
            int i = 0;
            int j = 0;
            foreach (Locus locus in dna.Locuses.LocusOrderEx())
            {
                // Устанавливаем локус 
                _Range = _Sheet.get_Range(rangeDna.ProfileList[i], misValue);
                _Range.set_Value(misValue, locus.Name);

                // Устанавливаем маркер
                _Range = _Sheet.get_Range(rangeDna.LocusesList[i], misValue);
                _Range.set_Value(misValue, locus.Panel);

                IEnumerable<Allele> allelies = locus.Allelies.OrderBy(n => n.Ord);
                if (allelies.Count() == 0)
                {
                    _Range = _Sheet.get_Range(rangeDna.AlleliesList[j], misValue);
                    _Range.set_Value(misValue, "");
                    j++;
                }
                else
                    foreach (Allele allele in allelies)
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

            return _Range;
        }

        /// <summary>
        /// Exporting a file in the Game Maker compatibility format
        /// </summary>
        public static void ToGeneMarkerFile(List<Profile> list, string fileName)
        {
            // Load fileStruct from db
            FileStruct fs = new FileStruct("gm");

            // Create dictionary for anchor header column to position value in file
            Dictionary<string, int> dic = new Dictionary<string, int>();
            for (int i = 0; i < fs.Columns.Count(); i++)
                dic.Add(fs.Columns[i], i);

            StringBuilder sb = new StringBuilder(fs.ListPosition.Replace(',', '\t') + "\r\n");
            foreach (Profile profile in list.ProfileOrder())
                foreach (Locus locus in profile.Locuses.LocusOrderEx())
                {
                    string[] str = new string[dic.Count];
                    foreach (var d in dic)
                        switch (d.Key)
                        {
                            case "Sample Name":
                                str[d.Value] = profile.Name;
                                break;
                            case "Run Name":
                                str[d.Value] = locus.Run;
                                break;
                            case "Panel":
                                str[d.Value] = locus.Panel;
                                break;
                            case "Marker":
                                str[d.Value] = locus.Name;
                                break;
                            case "Allele 1":
                                str[d.Value] = Common.Routing.GetStrOfArray(locus.Allelies.Select(n => n.Name).ToArray(), 0);
                                break;
                            case "Allele 2":
                                str[d.Value] = Common.Routing.GetStrOfArray(locus.Allelies.Select(n => n.Name).ToArray(), 1);
                                break;
                            case "Allele 3":
                                str[d.Value] = Common.Routing.GetStrOfArray(locus.Allelies.Select(n => n.Name).ToArray(), 2);
                                break;
                            case "Allele 4":
                                str[d.Value] = Common.Routing.GetStrOfArray(locus.Allelies.Select(n => n.Name).ToArray(), 3);
                                break;
                            case "Allele 5":
                                str[d.Value] = Common.Routing.GetStrOfArray(locus.Allelies.Select(n => n.Name).ToArray(), 4);
                                break;
                            default:
                                break;
                        }
                    sb.Append(str.Aggregate((n, next) => n + '\t' + next) + "\r\n");
                }
            File.WriteAllText(fileName, sb.ToString(), Encoding.Default);
        }


    }
}
