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
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо__известный_родитель__дедушка__бабушка__и_предполагаемый_родитель__.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "известный родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка (бабушка)");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,907E-021", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,560E+020", ct.InvertDirect.ToString("E3"));
        }

    }
}
