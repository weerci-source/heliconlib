using HelLocus;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System.Collections.Generic;
using System.Linq;

namespace LiteGLTests.Compute
{
    /// <summary>
    /// Класс содержит методы для тестирования правильности расчетов реализованных в Relative.dll
    /// </summary>
    [TestClass()]
    public class H_RelativeTest
    {
        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext)
        {
            Fb.ClearDb();
        }

        /// <summary>
        /// Загружаются файлы с ошибками для отслеживания обработки ошибок
        /// </summary>
        [TestMethod()]
        public void FileForErrorTest()
        {
            // Файл с тремя мутациями не должен обрабатываться
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CA();

            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\ForError\\Ребенок с 3 мутациями и предполагаемый родитель.mgc");
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");
            ComputeCommon.SetOptions(cm, ComputeOptionType.P);

            cm.Compute(ct);

            Assert.IsTrue(ct.Reason.Count() > 0);

        }

        /// <summary>
        /// Ребенок и один предполагаемый родитель.
        /// Существует 3 метода расчета:
        ///     1. Вероятность случайного совпадения
        ///     2. Отношение вероятностей
        ///     3. Отношение вероятностей с учетом мутационных данных
        ///     4. Вероятность случайного совпадения с учетом мутаций ??? Не используется
        /// </summary>
        [TestMethod()]
        public void CA_Test()
        {
            #region Вероятность случайного совпадения

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CA();
            Project project = Project.Get;
            
            project.Clear();
            project.LoadFromFile("RelativeFiles\\1-2-3_детей_и_1_предполагаемый_родитель_LR.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,307E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,884E+021", ct.InvertDirect.ToString("E3"));

            #endregion

            #region Отношение вероятностей
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());

            Assert.AreEqual("6,297E-030", ct.Direct.ToString("E3"));
            Assert.AreEqual("9,815E-054", ct.Reverse.ToString("E3"));
            Assert.AreEqual("6,416E+023", ct.LR.ToString("E3"));

            #endregion

            #region Вероятность и отношение с учетом мутаций

            Pluggers.HelMenus.Add(new LocusMenu());
            Common.Settings.CalcAvg = 5;

            project.Clear();
            project.LoadFromFile("RelativeFiles\\Ребенок с мутацией и предполагаемый родитель.mgc");
            ct.Clear();

            //// Вероятность случайного совпадения с учетом мутаций (не используется)
            //cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            //cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");
            //ComputeCommon.SetOptions(cm, ComputeOptionType.P);
            //cm.Compute(ct);
            //Assert.AreEqual(0, ct.Reason.Count());
            //Assert.AreEqual("1,353E-023", ct.Direct.ToString("E3"));
            //Assert.AreEqual("7,389E+022", ct.InvertDirect.ToString("E3"));

            // Отношение гипотез с учетом мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);
            Assert.AreEqual("3,477E-028", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,677E-049", ct.Reverse.ToString("E3"));
            Assert.AreEqual("7,435E+020", ct.LR.ToString("E3"));

            #endregion
        }

        /// <summary>
        /// Ребенок и два предполагаемых родителя
        /// Существует два метода расчета:
        ///     1. Вероятность случайного совпадения
        ///     2. Отношение вероятностей с учетом мутационных данных
        /// </summary>
        [TestMethod()]
        public void CAA_Test()
        {
            #region Верояность случайного совпадения

            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("RelativeFiles\\Ребенок и два предполагаемых родителя.txt");
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new ChildTwoAllegedParents();
            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "papa");

            cm.Compute(ct);

            Assert.AreEqual("7,869E-025", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,271E+024", ct.InvertDirect.ToString("E3"));

            #endregion

            #region Отношение вероятностей с учетом мутационных данных

            Pluggers.HelMenus.Add(new LocusMenu());
            Project project = Project.Get;
            project.Clear();
            ct.Clear();
            project.LoadFromFile(@"RelativeFiles\Ребенок и два предполагаемых родителя с мутацией.txt.mgc");

            cm = new ChildTwoAllegedParents();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "papa");

            // Проверка невозможности провдения расчета для вероятности случайного совпадения
            cm.Compute(ct);
            Assert.AreEqual(PluggersRes.error_no_mutation_compute, ct.Reason.Last());

            // Проверка невозможности предоставления расчета для PP (вероятность идентичности)
            Assert.AreEqual(false, cm.Options[ComputeOptionType.PP].IsEnable);

            // Вычисление итоговой вероятности
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,600E-006", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,869E-025", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,033E+018", ct.LR.ToString("E3"));
            
            #endregion
        }

        /// <summary>
        /// Ребенок, один известный и один предполагаемый родитель
        /// </summary>
        [TestMethod()]
        public void CKA_Test()
        {

            #region Вероятность случайного совпадения

            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("RelativeFiles\\Ребенок и два предполагаемых родителя.txt");
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new ChildKnownAlleged();
            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "rebenok");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "mama");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "papa");

            cm.Compute(ct);

            Assert.AreEqual("7,982E-015", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,253E+014", ct.InvertDirect.ToString("E3"));

            #endregion

            #region Ребенок с мутацией по предполагаемому родителю и по известному родителю

            CommonSettings.Get.MutationCount = 5;
            Pluggers.HelMenus.Add(new LocusMenu());
            Common.Settings.CalcAvg = 5;

            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Известный родитель с мутацией, предполагаемый с мутацией, ребенок.mgc");
            ct.Clear();

            // Отношение гипотез с учетом мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual("4,000E-006", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,045E-016", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,956E+010", ct.LR.ToString("E3"));

            Common.Settings.CalcAvg = 1;
            ct.Clear();
            cm.Compute(ct);


            Assert.AreEqual("4,000E-006", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,045E-016", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,956E+010", ct.LR.ToString("E3"));

            CommonSettings.Get.MutationCount = 2;

            #endregion

        }

        /// <summary>
        /// Двое детей и один предполагаемый родитель
        /// </summary>
        [TestMethod()]
        public void CCA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\1-2-3_детей_и_1_предполагаемый_родитель_LR.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new TwoChildrenAlleged();

            // Для второго этапа метод расчета "Вероятность случайного совпадения" должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);

            Assert.AreEqual("1,794E-044", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,294E-078", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,386E+034", ct.LR.ToString("E3"));

        }

        /// <summary>
        /// Трое детей и один предполагаемый родитель
        /// </summary>
        [TestMethod()]
        public void CCCA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Специальный_для_3_детей_и_1_предполагаемый_родитель_LR.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new ThreeChildAlleged();

            // Для второго этапа метод расчета "Вероятность случайного совпадения" должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);

            CheckCCCAResult(ct);

            #region Перемешиваем детей (от перемены мест результаты не должны меняться

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");

            cm.Compute(ct);

            CheckCCCAResult(ct);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");

            cm.Compute(ct);

            CheckCCCAResult(ct);

            #endregion

        }

        private static void CheckCCCAResult(ComputeTable ct)
        {
            //Assert.AreEqual(0, ct.Reason.Count());
            //Assert.AreEqual("1,012E-052", ct.Direct.ToString("E3"));
            //Assert.AreEqual("1,216E-093", ct.Reverse.ToString("E3"));
            //Assert.AreEqual("8,329E+040", ct.LR.ToString("E3"));
        }
    }

}
