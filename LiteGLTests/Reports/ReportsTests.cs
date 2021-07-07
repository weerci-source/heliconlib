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
using LiteGL.Research;
using System.Linq;

namespace LiteGL.Reports.Tests
{
    [TestClass()]
    public class ReportsTests
    {
        [TestMethod()]
        public void DoubleToReportTest()
        {
            double x = 1.23498436363;
            Assert.AreEqual(@"{\fs24 1,235}", RtfExcelOut.DoubleToReport(x));

            x = 0.000023498436363;
            Assert.AreEqual(@"{\fs24 2,35x10\super -05}", RtfExcelOut.DoubleToReport(x));

            x = 23498436363.2343535;
            Assert.AreEqual(@"{\fs24 2,35x10\super 10}", RtfExcelOut.DoubleToReport(x));
            Assert.AreEqual(@"{\fs24 2,35x10\super +10}", RtfExcelOut.DoubleToReport(x, true));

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
        public void ExcelToCardTest()
        {
            string path = @"Fusion_04.05.txt";
            string outPath = @"c:\temp\";

            IEnumerable<Profile> dna = Fb.Profile.LoadFromFile(path).Where(n => n.CountPerson == CountPerson.One);
            MarkerReport.ToGeneMarkerExcel(outPath, null, dna.ToList(), null);

        }

        [TestMethod()]
        public void ExcelToIk2Test()
        {
            string path = @"GE-291 Genotypes Table.txt";
            string outPath = @"c:\temp\";

            IEnumerable<Profile> smes = Fb.Profile.LoadFromFile(path).Where(n=>n.Name == "smes");
            MarkerReport.ToGeneMarkerExcel(outPath, null, null, smes.ToList());

            smes = Fb.Profile.LoadFromFile(path).Where(n => n.Name == "Face-1" || n.Name == "Face-1" || 
            n.Name == "Face-2" || n.Name == "Face-3");
            MarkerReport.ToGeneMarkerExcel(outPath, null, null, smes.ToList());


        }

        /// <summary>
        /// Exporting a file in the Game Maker compatibility format
        /// </summary>
        [TestMethod()]
        public void UploadToGeneMarkerFileTest()
        {
            string path = @"Smes 2x Genotypes Table.txt";
            ObservableCollection<Profile> profilies = Fb.Profile.LoadFromFile(path);
            Assert.AreEqual(0, profilies.FirstOrDefault(n=>n.Name == "Face-1").Locuses.FirstOrDefault(n=>n.Name == "Yindel").Allelies.Count);
            Assert.AreEqual(9, profilies.Count);

            string fileGeneMarker = @"c:\temp\1.txt";
            MarkerReport.ToGeneMarkerFile(profilies.ToList(), fileGeneMarker);
            ObservableCollection<Profile> geneMarkerProfile = Fb.Profile.LoadFromFile(fileGeneMarker);

            File.Delete(fileGeneMarker);

            Assert.AreEqual(9, geneMarkerProfile.Count);

            path = "412-CS7_AlleleReport.txt";
            profilies = Fb.Profile.LoadFromFile(path);
            Assert.AreEqual(2, profilies.Count);

            MarkerReport.ToGeneMarkerFile(profilies.ToList(), fileGeneMarker);
            geneMarkerProfile = Fb.Profile.LoadFromFile(fileGeneMarker);

            File.Delete(fileGeneMarker);

            Assert.AreEqual(2, geneMarkerProfile.Count);

        }
    }
}