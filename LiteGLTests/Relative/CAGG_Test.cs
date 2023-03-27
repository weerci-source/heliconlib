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

            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель__предполагаемый_дедушка_и_предполагаемая_бабушка_.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,273E-002", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,777E-017", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,899E+015", ct.LR.ToString("E3"));

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,273E-002", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,777E-017", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,899E+015", ct.LR.ToString("E3"));
        }


    }
}
