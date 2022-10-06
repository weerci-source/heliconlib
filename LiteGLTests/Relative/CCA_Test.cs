using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGLTests.Relative
{
    /// <summary>
    /// Метод расчета - двое детей и один предполагаемый родитель
    /// </summary>
    [TestClass]
    public class CCA_Test
    {
        IComputeMethod cm = new CCA();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        [TestMethod]
        public void P_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\1-2-3_детей_и_1_предполагаемый_родитель.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,408E-029", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,104E+028", ct.InvertDirect.ToString("E3"));
        }


        [TestMethod]
        public void LR_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\1-2-3_детей_и_1_предполагаемый_родитель.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,794E-044", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,294E-078", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,386E+034", ct.LR.ToString("E3"));


        }
    }
}
