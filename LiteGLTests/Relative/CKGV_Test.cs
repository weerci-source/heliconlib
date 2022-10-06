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
    /// Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка 
    /// </summary>
    [TestClass]
    public class CKGV_Test
    {
        IComputeMethod cm = new CKGV();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        [TestMethod]
        public void P_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\Дочь_бабушка_мама_папа.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дочь");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "мама");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "папа");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,402E-008", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,272E+007", ct.InvertDirect.ToString("E3"));
        }

    }
}
