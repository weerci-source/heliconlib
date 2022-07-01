using HelLocus;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using Relative.Progenitors;
using Relative.Siblings;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
            project.LoadFromFile("RelativeFiles\\Ошибка_анализа_профилей_при_мутации.mgc");
            ct.Clear();

            // Отношение гипотез с учетом мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок 1 (мут)");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Отец (предп)");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);
            Assert.AreEqual("2,961E-010", ct.Direct.ToString("E3"));
            Assert.AreEqual("3,977E-018", ct.Reverse.ToString("E3"));
            Assert.AreEqual("7,446E+007", ct.LR.ToString("E3"));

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
            IComputeMethod cm = new CAA();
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
            project.LoadFromFile(@"RelativeFiles\Ребенок и два предполагаемых родителя с мутацией.mgc");

            cm = new CAA();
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
            IComputeMethod cm = new CKA();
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
            project.LoadFromFile("RelativeFiles\\Ошибка_анализа_профилей_при_мутации.mgc");
            ct.Clear();

            // Отношение гипотез с учетом мутаций
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок 1 (мут)");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Мать (известная)");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Отец (предп)");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual("6,400E-003", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,594E-010", ct.Reverse.ToString("E3"));
            Assert.AreEqual("4,014E+007", ct.LR.ToString("E3"));


            Common.Settings.CalcAvg = 1;
            ct.Clear();
            cm.Compute(ct);


            Assert.AreEqual("6,400E-003", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,594E-010", ct.Reverse.ToString("E3"));
            Assert.AreEqual("4,014E+007", ct.LR.ToString("E3"));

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
            IComputeMethod cm = new CCA();

            // Для третьего этапа метод расчета PP должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            #region Расчет вероятности LR
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            cm.Compute(ct);

            Assert.AreEqual("1,794E-044", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,294E-078", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,386E+034", ct.LR.ToString("E3"));
            #endregion

            #region Расчет вероятности случайного совпадения

            ComputeCommon.SetOptions(cm, ComputeOptionType.P);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,408E-029", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,104E+028", ct.InvertDirect.ToString("E3"));

            #endregion


        }

        [TestMethod()]
        public void CCKA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Двое детей, один известный и один предпалогаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCKA();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.P);

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,112E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("8,991E+021", ct.InvertDirect.ToString("E3"));

            // Меняем профили детей местами
            ct.Clear();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,112E-022", ct.Direct.ToString("E3"));
            Assert.AreEqual("8,991E+021", ct.InvertDirect.ToString("E3"));
        }

        [TestMethod()]
        public void CCCKA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Трое детей один известный и один предполагаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCCKA();

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[4].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            ComputeCommon.SetOptions(cm, ComputeOptionType.P);

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("7,699E-037", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,299E+036", ct.InvertDirect.ToString("E3"));

            // Меняем профили детей местами
            ct.Clear();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("7,699E-037", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,299E+036", ct.InvertDirect.ToString("E3"));

            ct.Clear();
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("7,699E-037", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,299E+036", ct.InvertDirect.ToString("E3"));

        }

        /// <summary>
        /// Трое детей и один предполагаемый родитель
        /// </summary>
        [TestMethod()]
        public void CCCA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Трое детей один известный и один предполагаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCCA();

            // Для второго этапа метод расчета "Вероятность случайного совпадения" должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            #region Расчет LR

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);

            cm.Compute(ct);

            CheckCCCA_LR_Result(ct);

            /// Перемешиваем детей (от перемены мест результаты не должны меняться

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            CheckCCCA_LR_Result(ct);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            CheckCCCA_LR_Result(ct);

            #endregion

            #region Calculate P
            ComputeCommon.SetOptions(cm, ComputeOptionType.P);

            cm.Compute(ct);

            CheckCCCA_P_Result(ct);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_3");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");

            cm.Compute(ct);

            CheckCCCA_P_Result(ct);

            #endregion

        }

        /// <summary>
        /// Двое детей и два предполагаемых родителя
        /// </summary>
        [TestMethod()]
        public void CCAA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Трое детей один известный и один предполагаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CCAA();

            // Для второго этапа метод расчета "Вероятность случайного совпадения" должен быть не доступен
            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,541E-064", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,805E+063", ct.InvertDirect.ToString("E3"));

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,541E-064", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,805E+063", ct.InvertDirect.ToString("E3"));

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,541E-064", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,805E+063", ct.InvertDirect.ToString("E3"));

        }

        [TestMethod()]
        public void CCCAA_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Трое детей один известный и один предполагаемый родитель.mgc");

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
            CCCAA_P_Result(ct);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_2");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            CCCAA_P_Result(ct);

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");

            Assert.AreEqual(0, ct.Reason.Count());
            CCCAA_P_Result(ct);
        }

        [TestMethod()]
        public void CGV_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Ребенок бабушка (дедушка) предполагаемый родитель.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CGV();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.LR].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Известный родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,961E-015", ct.Direct.ToString("E3"));
            Assert.AreEqual("3,377E+014", ct.InvertDirect.ToString("E3"));

        }

        [TestMethod()]
        public void CKGV_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо__известный_родитель__дедушка__бабушка__и_предполагаемый_родитель__.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CKGV();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.LR].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "известный родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка (бабушка)");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "предполагаемый родитель");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,907E-021", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,560E+020", ct.InvertDirect.ToString("E3"));

        }

        [TestMethod()]
        public void CG_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо_и_предполагаемый_дедушка__предполагаемая_бабушка__.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CG();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,425E-008", ct.Direct.ToString("E3"));
            Assert.AreEqual("9,058E-015", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,573E+006", ct.LR.ToString("E3"));
        }

        [TestMethod()]
        public void CGG_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо__предполагаемый_дедушка_и_предполагаемая_бабушка.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CGG();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,624E-014", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,693E-023", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,551E+009", ct.LR.ToString("E3"));

            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "дедушка");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,624E-014", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,693E-023", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,551E+009", ct.LR.ToString("E3"));
        }

        [TestMethod()]
        public void CAG_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Ребенок предполагаемый родитель бабушка.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CAG();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок_1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,801E-015", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("5,604E+023", ct.LR.ToString("E3"));
        }

        [TestMethod()]
        public void CAGG_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Ребенок предполагаемый родитель бабушка и дедушка.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CAGG();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Предполагаемый родитель");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Дедушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,635E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,272E+034", ct.LR.ToString("E3"));

            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Дедушка");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Бабушка");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,635E-004", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,999E-039", ct.Reverse.ToString("E3"));
            Assert.AreEqual("9,272E+034", ct.LR.ToString("E3"));

        }

        [TestMethod()]
        public void CS_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо_и_один_предполагаемый_брат__сестра__.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CS();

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

        [TestMethod()]
        public void CSS_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо_и_два_предполагаемых_брата__сестры__.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CSS();

            Assert.IsFalse(cm.Options[ComputeOptionType.PP].IsEnable);
            Assert.IsFalse(cm.Options[ComputeOptionType.P].IsEnable);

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
            Assert.AreEqual("1,191E-012", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,573E-025", ct.Reverse.ToString("E3"));
            Assert.AreEqual("4,628E+012", ct.LR.ToString("E3"));

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "проверяемый");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "2 брат (сестра)");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "1 брат (сестра)");

            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,191E-012", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,573E-025", ct.Reverse.ToString("E3"));
            Assert.AreEqual("4,628E+012", ct.LR.ToString("E3"));
        }

        [TestMethod()]
        public void CAS_Test()
        {
            Project project = Project.Get;
            project.Clear();
            project.LoadFromFile("RelativeFiles\\Проект_для_GL__проверяемое_лицо__один_предполагаемый_родитель__предполагаемый_брат_сестра_.mgc");

            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new CAS();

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
        #region Help

        private static void CCCAA_P_Result(ComputeTable ct)
        {
            Assert.AreEqual("1,385E-070", ct.Direct.ToString("E3"));
            Assert.AreEqual("7,222E+069", ct.InvertDirect.ToString("E3"));
        }
        private void CheckCCCA_P_Result(ComputeTable ct)
        {
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("8,006E-029", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,249E+028", ct.InvertDirect.ToString("E3"));
        }

        private static void CheckCCCA_LR_Result(ComputeTable ct)
        {
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,984E-038", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,385E-070", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,433E+032", ct.LR.ToString("E3"));
        }

        #endregion
    }

}
