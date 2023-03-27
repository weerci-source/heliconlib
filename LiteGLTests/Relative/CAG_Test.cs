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
    /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR) CAG — [1] стр.108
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
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель_и_предполагаемый_дедушка___бабушка_.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,584E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,777E-017", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,651E+013", ct.LR.ToString("E3"));

            // Расчет при наличии мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "родитель");

            cm.Compute(ct);


            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual(2, ct.Mutants.Count());
            Assert.AreEqual("5,925E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,777E-017", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,134E+013", ct.LR.ToString("E3"));
        }


    }
}
