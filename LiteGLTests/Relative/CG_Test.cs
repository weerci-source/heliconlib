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
    /// Проверяемое лицо и предполагаемая бабушка (дедушка) (LR) — [1] стр.98
    /// </summary>
    [TestClass()]
    public class CG_Test
    {

        IComputeMethod cm = new CG();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        
        [TestMethod()]
        public void LR_Test()
        {
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо_и_предполагаемый_дедушка__предполагаемая_бабушка__.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,465E-008", ct.Direct.ToString("E3"));
            Assert.AreEqual("9,058E-015", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,618E+006", ct.LR.ToString("E3"));
        }

        
    }
}
