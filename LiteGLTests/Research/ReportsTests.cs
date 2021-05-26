using Microsoft.VisualStudio.TestTools.UnitTesting;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Research.Tests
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
    }
}