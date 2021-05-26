using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using LiteGL.ViewModels;
using LiteGL.CommonSet;
using System.Linq;
using LiteGL.Model;
using LiteGL.Data;
using System.Collections.ObjectModel;

namespace LiteGLTests.ViewModels
{
    /// <summary>
    /// Сводное описание для UnitTest1
    /// </summary>
    [TestClass]
    public class MdiProfileTest
    {
        private IEnumerable<Profile> Profiles { get; set; } = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");
        private FrameProfileVM FrameProfile { get; set; }

        public MdiProfileTest()
        {
            Common.Res.Load();
            Profile profile = Profiles.Where(n => n.Name == "Neg_K").FirstOrDefault();
            FrameProfile = new FrameProfileVM(profile, new ObservableCollection<IDialogViewModel>());
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Получает или устанавливает контекст теста, в котором предоставляются
        ///сведения о текущем тестовом запуске и обеспечивается его функциональность.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Дополнительные атрибуты тестирования
        //
        // При написании тестов можно использовать следующие дополнительные атрибуты:
        //
        // ClassInitialize используется для выполнения кода до запуска первого теста в классе
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // ClassCleanup используется для выполнения кода после завершения работы всех тестов в классе
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // TestInitialize используется для выполнения кода перед запуском каждого теста 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // TestCleanup используется для выполнения кода после завершения каждого теста
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void DirectIdentCommandTest()
        {
            FrameProfile.Profile = Profiles.Where(n => n.Name == "Neg_K").FirstOrDefault();
            FrameProfile.DirectIdentCommand.Execute(null);

            if (FrameProfile.Dialogs.Last() is MessageBoxVM dlg)
                Assert.IsTrue(dlg.Message.Contains(Common.Res.ExceptionExistsAlleleForLocus));

            FrameProfile.Profile = Profiles.Where(n => n.Name == "test").FirstOrDefault();
            FrameProfile.DirectIdentCommand.Execute(null);

            if (FrameProfile.Dialogs.Last() is MessageBoxVM dlg1)
                Assert.IsTrue(dlg1.Message.Contains(Common.Res.DirectIdentity_Message));
        }

        [TestMethod]
        public void DirectIdentToWordCommandTest()
        {
            FrameProfile.Profile = Profiles.Where(n => n.Name == "Neg_K").FirstOrDefault();
            FrameProfile.DirectIdentToWordCommand.Execute(null);
            if (FrameProfile.Dialogs.Last() is MessageBoxVM dlg)
                Assert.IsTrue(dlg.Message.Contains(Common.Res.ExceptionExistsAlleleForLocus));

            FrameProfile.Profile = Profiles.Where(n => n.Name == "test").FirstOrDefault();
            FrameProfile.DirectIdentToWordCommand.Execute(null);
            if (FrameProfile.Dialogs.Last() is MessageBoxVM dlg1)
                Assert.IsTrue(dlg1.Message.Contains(Common.Res.DirectIdentity_Message));



        }

    }
}
