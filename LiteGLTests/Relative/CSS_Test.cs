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
    /// Проверяемое лицо и два предполагаемых брата (сестры) (LR) — [1] стр.90
    /// </summary>
    [TestClass()]
    public class CSS_Test
    {

        IComputeMethod cm = new CSS();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;


        [TestMethod()]
        public void LR_Test()
        {
            project.LoadFromFile(@"Relative\Проект_для_GL__проверяемое_лицо_и_два_предполагаемых_брата__сестры__.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "1 брат (сестра)");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "2 брат (сестра)");

            cm.Compute(ct);

            Assert.IsTrue(ct.Mutants.Count() == 2);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("D13S317", ct.Mutants[0].Locus.Name);
            Assert.AreEqual("D16S539", ct.Mutants[1].Locus.Name);

            ct.Items = new ObservableCollection<ComputeRow>(ct.Items.Except(ct.Mutants));
            cm.AddLastRow(ct);

            Assert.AreEqual(0, ct.Mutants.Count());
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,969E-009", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,288E-022", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,257E+012", ct.LR.ToString("E3"));

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "2 брат (сестра)");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "1 брат (сестра)");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,969E-009", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,288E-022", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,257E+012", ct.LR.ToString("E3"));
        }


    }
}
