using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Research;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace LiteGL.ViewModels.Tests
{
    /// <summary>
    /// Класс проверки расчета родства
    /// </summary>
    [TestClass()]
    public class ResearchCognationTests
    {
        [TestMethod()]
        public void CognationVMTest()
        {
            //Загружаем профили из файла мама, папа, ребенок
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("GE-295 Genotypes Table.txt.csv");

            CognationVM cognationVM = new CognationVM(profiles);

            // Ребенок прямая идентификация
            cognationVM.SelectedChild.Execute(cognationVM._Profiles.Where(n => n.Name == "rebenok").FirstOrDefault());
            cognationVM.PresenterView.MoveCurrentToLast();
            CognationPresenter cp = (CognationPresenter)cognationVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,201E+036", cp.DirectR.ToString("E3"));

            //Ребенок и один предполпгпемый родитель
            cognationVM.SelectedFirstParent.Execute(cognationVM._Profiles.Where(n => n.Name == "mama").FirstOrDefault());
            cognationVM.PresenterView.MoveCurrentToLast();
            cp = (CognationPresenter)cognationVM.PresenterView.CurrentItem;
            Assert.AreEqual("3,465E+008", cp.DirectR.ToString("E3"));

            // Два предполагаемых родителя
            cognationVM.SelectedSecondParent.Execute(cognationVM._Profiles.Where(n => n.Name == "papa").FirstOrDefault());
            cognationVM.PresenterView.MoveCurrentToLast();
            cp = (CognationPresenter)cognationVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,271E+024", cp.DirectR.ToString("E3"));

            // Один известный и один предполагаемый родитель
            cognationVM.CheckKnown.Execute(true);
            cognationVM.PresenterView.MoveCurrentToLast();
            cp = (CognationPresenter)cognationVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,253E+014", cp.DirectR.ToString("E3"));
        }

        [TestMethod]
        public void CognitionReasonTest()
        {
            Common.Res.Load();

            CognationPresenter.Build(null, null);
            Assert.AreEqual(Common.Res.CognationWindow_Reason1, CognationPresenter.Reason);

            //Загружаем профили из файла мама, папа, ребенок
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");

            Profile child = profiles.Where(n => n.Name == "3").FirstOrDefault();
            Profile first = profiles.Where(n => n.Name == "1").FirstOrDefault();
            Profile second = profiles.Where(n => n.Name == "2").FirstOrDefault();

            CognationPresenter.Build(child, first, second, false, false);
            Assert.AreEqual("D3S1358", CognationPresenter.ExcludedLocuses);
            Assert.AreEqual(5, CognationPresenter.Presenter.Count);

        }

        [TestMethod]
        public void CognationUnknownAlleleTest()
        {
            Common.Res.Load();

            //Загружаем профили из файла мама, папа, ребенок
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("not_full_unknown.txt");

            Profile child = profiles.Where(n => n.Name == "Ne polnaya cmes").FirstOrDefault();
            Profile first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            Profile second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();

            List<CognationPresenter> res = CognationPresenter.Build(child, first, second, false, false);
            Assert.AreEqual("7,650E-005", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("1,307E+004", res[res.Count - 1].DirectRR.ToString("E3"));

        }

        [TestMethod]
        public void CognationPminTest()
        {
            Common.Res.Load();

            //Загружаем профили из файла мама, папа, ребенок
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("not_full_unknown.txt");

            Profile child = profiles.Where(n => n.Name == "Ne polnaya cmes").FirstOrDefault();
            child.Locuses[0].Allelies[0].Freq = 0.0001;
            Profile first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            Profile second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();

            // Устанавливаем расчет с приоритетом P min
            Common.Settings.Pmin = true;
            List<CognationPresenter> res = CognationPresenter.Build(child, first, second, false, false);
            Assert.AreEqual("1,006E-007", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("9,942E+006", res[res.Count - 1].DirectRR.ToString("E3"));

            // Устанавливаем расчет с приоритетом для частот из базы
            Common.Settings.Pmin = false;
            res = CognationPresenter.Build(child, first, second, false, false);
            Assert.AreEqual("3,353E-008", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("2,982E+007", res[res.Count - 1].DirectRR.ToString("E3"));
        }
    }
}