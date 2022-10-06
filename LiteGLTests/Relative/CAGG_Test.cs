using HelLocus;
using LiteGL.CommonSet;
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
    /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR) — [1] стр.113
    /// </summary>
    [TestClass()]
    public class CAGG_Test
    {
        IComputeMethod cm = new CAGG();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {

            project.LoadFromFile(@"Relative\Ребенок предполагаемый родитель бабушка и дедушка.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Дедушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,635E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,272E+034", ct.LR.ToString("E3"));

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Дедушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,635E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,272E+034", ct.LR.ToString("E3"));
        }


    }
}
