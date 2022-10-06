using LiteGL.Compute;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Двое дететей, один известный и один предполагаемый родитель
    /// </summary>
    [TestClass()]
    public class CCKA_Test
    {
        [TestMethod()]
        public void P_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile(@"Relative\Двое детей, один известный и один предпалогаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCKA();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.P);

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,112E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("8,991E+021", ct.InvertDirect.ToString("E3"));

            // Меняем профили детей местами
            ct.Clear();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,112E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("8,991E+021", ct.InvertDirect.ToString("E3"));
        }
    }
}
