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
using System.Threading.Tasks;

namespace Relative
{
    /// <summary>
    /// Ребенок и один предполагаемый родитель.
    /// Существует 3 метода расчета:
    ///     1. Вероятность случайного совпадения
    ///     2. Отношение вероятностей
    ///     3. Отношение вероятностей с учетом мутационных данных
    ///     4. Вероятность случайного совпадения с учетом мутаций ??? Не используется
    /// </summary>

    [TestClass()]
    public class CA_Test
    {

        IComputeMethod cm = new CA();
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;

        [TestMethod()]
        public void P_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\1-2-3_детей_и_1_предполагаемый_родитель.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,307E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,884E+021", ct.InvertDirect.ToString("E3"));

        }

        [TestMethod()]
        public void LR_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\1-2-3_детей_и_1_предполагаемый_родитель.mgc");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());

            Assert.AreEqual("6,297E-030", ct.Direct.ToString("E3"));
            Assert.AreEqual("9,815E-054", ct.Reverse.ToString("E3"));
            Assert.AreEqual("6,416E+023", ct.LR.ToString("E3"));

        }

        [TestMethod()]
        public void LR_Mutation_Test()
        {
            // Считываем данные о муцтациях
            Pluggers.HelMenus.Add(new LocusMenu());
            Common.Settings.CalcAvg = 5;

            project.Clear();
            project.LoadFromFile(@"Relative\Ошибка_анализа_профилей_при_мутации.mgc");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок 1 (мут)");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Отец (предп)");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());

            Assert.AreEqual("8,883E-013", ct.Direct.ToString("E3"));
            Assert.AreEqual("3,977E-018", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,234E+005", ct.LR.ToString("E3"));
        }

        [TestMethod()]
        public void PP_Test()
        {
            project.Clear();
            project.LoadFromFile(@"Relative\1-2-3_детей_и_1_предполагаемый_родитель.mgc");

            ComputeCommon.SetOptions(cm, ComputeOptionType.PP);
            ct.Clear();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());

            Assert.AreEqual("5,307E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,884E+021", ct.InvertDirect.ToString("E3"));
            Assert.AreEqual(100, ct.Probability);

        }

    }
}
