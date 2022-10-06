using HelLocus;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Ребенок, один известный и один предполагаемый родитель
    /// 1. Вероятность случайного совпадения
    /// 2. Отношение вероятностей с учетом мутационных данных
    /// </summary>

    [TestClass()]
    public class CKA_Test
    {
        [TestMethod()]
        public void P_Test()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile(@"Relative\Ребенок и два предполагаемых родителя.txt");
            ComputeTable ct = new ComputeTable();

            IComputeMethod cm = new CKA();

            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "papa");

            cm.Compute(ct);

            Assert.AreEqual("7,982E-015", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,253E+014", ct.InvertDirect.ToString("E3"));
        }

        [TestMethod()]
        public void LR_Mutation_Test()
        {
            CommonSettings.Get.MutationCount = 5;
            Pluggers.HelMenus.Add(new LocusMenu());
            Common.Settings.CalcAvg = 5;

            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile(@"Relative\Ошибка_анализа_профилей_при_мутации.mgc");

            ComputeTable ct = new ComputeTable();
            ct.Clear();

            IComputeMethod cm = new CKA();
            // Отношение гипотез с учетом мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок 1 (мут)");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Мать (известная)");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Отец (предп)");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual("1,920E-005", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,594E-010", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,204E+005", ct.LR.ToString("E3"));

        }
    }
}
