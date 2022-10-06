using LiteGL.Compute;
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
    /// Метод расчета: трое детей и один предполагаемый родитель
    /// </summary>
    [TestClass]
    public class CCCA_Test
    {
        IComputeMethod cm = new CCCA();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        [TestMethod]
        public void P_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\Трое детей один известный и один предполагаемый родитель.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("8,006E-029", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,249E+028", ct.InvertDirect.ToString("E3"));

        }


        [TestMethod]
        public void LR_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\Трое детей один известный и один предполагаемый родитель.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,984E-038", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,385E-070", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,433E+032", ct.LR.ToString("E3"));

        }
    }
}
