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
    }
}
