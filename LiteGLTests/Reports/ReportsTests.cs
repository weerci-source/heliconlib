using LiteGL.Reports;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using OfficeOpenXml;

namespace LiteGL.Reports.Tests
{
    [TestClass()]
    public class ReportsTests
    {
        [TestMethod()]
        public void UploadTest()
        {

            string path = @"test.txt";
            ObservableCollection<Profile> profilies = Fb.Profile.LoadFromFile(path);
            Assert.AreEqual(12, profilies.Count);

            //ReportToWord report = new ReportToWord();
            //List<CognationPresenter> list = CognationPresenter.Build(profilies[3], null);
            //new ReportToWord().Upload(list, Settings.Item[NC.direct_word]);
        }

        [TestMethod()]
        public void ToRtfTest()
        {
            List<string> header = new List<string> { "1", "2", "3" };
            List<List<string>> body = new List<List<string>> {
                new List<string>{ "a", "b", "c" },
                new List<string>{ "d","e","f" },
                new List<string>{ $"{Common.Res.CompareWindow_Total}", "", "10" }
            };

            ToRtf toRtf = new ToRtf(header, body);
            string rtfStr = toRtf.RTF;
            Assert.AreEqual($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3000\pard\intbl\qc\lang1049\b\f0 1\cell 2\cell 3\cell\row\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3000\pard\intbl\qc\lang1049\b\f0 a\b0\cell b\cell c\cell\row\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3000\pard\intbl\qc\lang1049\b\f0 d\b0\cell e\cell f\cell\row\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3000\pard\intbl\qc\lang1049\b\f0 {Common.Res.CompareWindow_Total}\b0\cell \cell 10\cell\row", rtfStr);
        }

        [TestMethod()]
        public void ExcelTest()
        {
            Excel.Application ex = new Excel.Application() { Visible = false };
            Excel.Workbook bk, bk1;

            try
            {
                string text = Fb.Dictionary.LoadReportFromDb(Settings.ToExcel(NC.template_dnk));
                File.WriteAllBytes(Common.Settings.TEMP_PATH, Convert.FromBase64String(text));
                bk = ex.Workbooks.Add(Common.Settings.TEMP_PATH);
                bk1 = ex.Workbooks.Open(Fb.Dictionary.LoadReportFromDb(Settings.ToExcel(NC.template_dnk)));
                Excel.Worksheet sh = ex.Sheets[1];
            }
            finally
            {
                ex.Quit();
            }

        }

        [TestMethod()]
        public void LoadFromDbTest()
        {

            //Fb.Dictionary.SaveSettingToDb("test", "test", Convert.ToBase64String(File.ReadAllBytes(@"C:\temp\DNA.xlsx")));
            //string text = Fb.Dictionary.LoadSettingFromDb("test");
            //File.WriteAllBytes(@"C:\temp\DNA1.xlsm", Convert.FromBase64String(text));
            //ExcelPackage e = new ExcelPackage(new MemoryStream(Convert.FromBase64String(text)));
            //ExcelWorksheet ws = e.Workbook.Worksheets[1];
            //ws.Cells["A20"].Value = "Date";
            //File.WriteAllBytes(@"c:\temp\test1.xlsx", e.GetAsByteArray());

            //string text = Fb.Dictionary.LoadSettingFromDb("TEMPLATE_IKL_E");
            //File.WriteAllBytes(@"C:\temp\DNA1.xlsm", Convert.FromBase64String(text));
            //ExcelPackage e = new ExcelPackage(new MemoryStream(Convert.FromBase64String(text)));
            //ExcelWorksheet ws = e.Workbook.Worksheets[1];
            //ws.Cells["A20"].Value = "Date";
            //File.WriteAllBytes(@"c:\temp\test1.xlsx", e.GetAsByteArray());

            EpReport.ToExcel();


        }
    }
}