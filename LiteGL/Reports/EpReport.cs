using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using MegaC.Reports;
using Microsoft.Office.Interop.Excel;
using OfficeOpenXml;
using System;
using System.IO;
using System.Collections.Generic;
using Excel = Microsoft.Office.Interop.Excel;


namespace LiteGL.Reports
{
    public class EpReport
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

        public ExcelPackage ExcelPackage { get; set; }

        public void LoadFromDb(NC nc)
        {
            string text = Fb.Dictionary.LoadReportFromDb(Settings.ToExcel(nc));

            MemoryStream str = new MemoryStream(Convert.FromBase64String(text));
            ExcelPackage = new ExcelPackage(str);

        }
    }
}
