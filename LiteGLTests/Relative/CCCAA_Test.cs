using LiteGL.Compute;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Двое дететей, один известный и один предполагаемый родитель
    /// </summary>
    [TestClass()]
    public class CCCАA_Test
    {
        [TestMethod()]
        public void P_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile(@"Relative\Трое детей один известный и один предполагаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCCAA();

            // Для второго этапа метод расчета "Вероятность случайного совпадения" должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[4].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,385E-070", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,222E+069", ct.InvertDirect.ToString("E3"));

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,385E-070", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,222E+069", ct.InvertDirect.ToString("E3"));

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,385E-070", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,222E+069", ct.InvertDirect.ToString("E3"));
        }
    }
}
