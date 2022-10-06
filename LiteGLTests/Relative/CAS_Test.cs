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
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра) (LR) — [1] стр.94
    /// </summary>
    [TestClass()]
    public class CAS_Test
    {

        IComputeMethod cm = new CAS();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель__предполагаемый_брат_сестра_.mgc");

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "предполагаемый родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "предполагаемый брат");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("6,287E-023", ct.Direct.ToString("E3"));
            Assert.AreEqual("3,787E-058", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,660E+035", ct.LR.ToString("E3"));
        }


    }
}
