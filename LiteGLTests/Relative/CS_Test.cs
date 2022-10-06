using HelLocus;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using Relative.Progenitors;
using Relative.Siblings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Проверяемое лицо и один предполагаемый брат (сестра)  (LR) — [1] стр.86
    /// </summary>
    [TestClass()]
    public class CS_Test
    {

        IComputeMethod cm = new CS();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо_и_один_предполагаемый_брат__сестра__.mgc");


            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "предполагаемый брат (сестра)");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,085E-013", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,641E-018", ct.Reverse.ToString("E3"));
            Assert.AreEqual("7,894E+004", ct.LR.ToString("E3"));
        }


    }
}
