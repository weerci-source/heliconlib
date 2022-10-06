using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using Relative.Progenitors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Метод расчета - двое детей и один предполагаемый родитель
    /// </summary>
    [TestClass]
    public class CGV_Test
    {
        IComputeMethod cm = new CGV();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        [TestMethod]
        public void P_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\Дочь_бабушка_мама_папа.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дочь");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "папа");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("8,446E-006", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,184E+005", ct.InvertDirect.ToString("E3"));
        }
        
    }
}
