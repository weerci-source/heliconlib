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
    /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR) — [1] стр.108
    /// </summary>
    [TestClass()]
    public class CAG_Test
    {
        IComputeMethod cm = new CAG();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {

            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile(@"Relative\Ребенок предполагаемый родитель бабушка.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,801E-015", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("5,604E+023", ct.LR.ToString("E3"));
        }


    }
}
