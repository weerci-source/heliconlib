using HelLocus;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LiteGLTests
{
    /// <summary>
    /// Ребенок и два предполагаемых родителя
    /// Существует два метода расчета:
    ///     1. Вероятность случайного совпадения
    ///     2. Отношение вероятностей с учетом мутационных данных
    /// </summary>
    [TestClass]
    public class CAA_Test
    {
        [TestMethod]
        public void P_Test()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile(@"Relative\Ребенок и два предполагаемых родителя.txt");
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CAA();
            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "papa");

            cm.Compute(ct);

            Assert.AreEqual("7,869E-025", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,271E+024", ct.InvertDirect.ToString("E3"));

        }

        [TestMethod]
        public void LR_Test()
        {
            Pluggers.HelMenus.Add(new LocusMenu());
            Project project = Project.Get;
            project.Clear();

            ComputeTable ct = new ComputeTable();
            ct.Clear();
            project.LoadFromFile(@"Relative\Ребенок и два предполагаемых родителя с мутацией.mgc");

            IComputeMethod cm = new CAA();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "papa");

            // Проверка невозможности провдения расчета для вероятности случайного совпадения
            cm.Compute(ct);
            Assert.AreEqual(PluggersRes.error_no_mutation_compute, ct.Reason.Last());

            // Вычисление итоговой вероятности
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,600E-006", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,869E-025", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,033E+018", ct.LR.ToString("E3"));

        }
    }
}
