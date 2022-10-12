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
    /// Проверяемое лицо, предполагаемые бабушка и дедушка (LR) — [1] стр.103
    /// </summary>
    [TestClass()]
    public class CGG_Test
    {
        IComputeMethod cm = new CGG();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {

            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо__предполагаемый_дедушка_и_предполагаемая_бабушка.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,790E-014", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,693E-023", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,648E+009", ct.LR.ToString("E3"));

            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,790E-014", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,693E-023", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,648E+009", ct.LR.ToString("E3"));
        }


    }
}
