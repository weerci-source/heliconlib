using Blend;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Research;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;



namespace LiteGL.ViewModels.Tests
{
    /// <summary>
    /// Класс проверки расчета смесей
    /// </summary>
    [TestClass()]
    public class ResearchBlendTests
    {

        /// <summary>
        /// Прямая идентификация - вероятность случайного совпадения
        /// </summary>
        [TestMethod()]
        public void DirectTest()
        {
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new Direct();
            Project project = Project.Get;
            project.LoadFromFile("RelativeFiles\\1-2-3_детей_и_1_предполагаемый_родитель_LR.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,322E-067", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,879E+066", ct.InvertDirect.ToString("E3"));
        }

        /// <summary>
        /// Тестирование правильности расчетов смеси
        /// </summary>
        [TestMethod()]
        public void BlendTest()
        {
            // Загркжаем профили из файла Smes 2x Genotypes Table.txt
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");

            BlendVME blendVM = new BlendVME(profiles);
            ComboBox comboBox = new ComboBox();

            // Смесь двух лиц. Два предполагаемых лица
            RadioButton radioButton = new RadioButton
            {
                Name = "rbP1P2"
            };
            blendVM.SelectMethod.Execute(radioButton);
            comboBox.ItemsSource = profiles;
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Smes").FirstOrDefault();
            comboBox.Name = "cbBlend";
            blendVM.SelectPerson.Execute(comboBox);
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            comboBox.Name = "cbFirst";
            blendVM.SelectPerson.Execute(comboBox);
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();
            comboBox.Name = "cbSecond";
            blendVM.SelectPerson.Execute(comboBox);
            blendVM.PresenterView.MoveCurrentToLast();
            BlendPresenter bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("2,327E+040", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("4,298E-041", bp.DirectR.ToString("E3"));
            Assert.AreEqual("2,327E+040", bp.DirectRR.ToString("E3"));

            // Смесь двух лиц: одно известное, одно предполагаемое
            radioButton.Name = "rbKnownP1";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("8,188E+025", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,221E-026", bp.DirectR.ToString("E3"));
            Assert.AreEqual("8,188E+025", bp.DirectRR.ToString("E3"));

            // Смесь двух лиц: одно предполагаемое, одно неизвестное
            radioButton.Name = "rbP1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("2,841E+014", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("3,519E-015", bp.ReverceLRR.ToString("E3"));
            Assert.AreEqual("1,221E-026", bp.DirectR.ToString("E3"));
            Assert.AreEqual("8,188E+025", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("4,298E-041", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("2,327E+040", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("2,841E+014", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("3,519E-015", bp.ReverceLRR.ToString("E3"));

            // Загркжаем профили из файла GE-291 Genotypes Table.txt
            profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");
            blendVM = new BlendVME(profiles);

            // Смесь трех лиц. Три предполагаемых лица
            radioButton.Name = "rbP1P2P3";
            blendVM.SelectMethod.Execute(radioButton);
            comboBox.ItemsSource = profiles;
            comboBox.SelectedItem = profiles.Where(n => n.Name == "smes").FirstOrDefault();
            comboBox.Name = "cbBlend";
            blendVM.SelectPerson.Execute(comboBox);
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            comboBox.Name = "cbFirst";
            blendVM.SelectPerson.Execute(comboBox);
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();
            comboBox.Name = "cbSecond";
            blendVM.SelectPerson.Execute(comboBox);
            comboBox.SelectedItem = profiles.Where(n => n.Name == "Face-3").FirstOrDefault();
            comboBox.Name = "cbThird";
            blendVM.SelectPerson.Execute(comboBox);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("3,769E+046", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("2,653E-047", bp.DirectR.ToString("E3"));
            Assert.AreEqual("3,769E+046", bp.DirectRR.ToString("E3"));

            // Смесь трех лиц. Одно известное и два предполагаемых лица
            radioButton.Name = "rbKnownP1P";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("5,771E+034", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,733E-035", bp.DirectR.ToString("E3"));
            Assert.AreEqual("5,771E+034", bp.DirectRR.ToString("E3"));

            // Смесь трех лиц. Одно известное и одно предполагаемое, одно неизвестное
            radioButton.Name = "rpKnownP1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("2,083E+014", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("3,609E-021", bp.DirectR.ToString("E3"));
            Assert.AreEqual("2,771E+020", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("1,733E-035", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("5,771E+034", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("2,083E+014", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("4,802E-015", bp.ReverceLRR.ToString("E3"));

            // Смесь трех лиц. Два предполагаемых, одно неизвестное
            radioButton.Name = "rpP1P1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,360E+026", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("3,609E-021", bp.DirectR.ToString("E3"));
            Assert.AreEqual("2,771E+020", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("2,653E-047", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("3,769E+046", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("1,360E+026", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("7,352E-027", bp.ReverceLRR.ToString("E3"));

            // Смесь трех лиц. Одно предполагаемое, два неизвестных
            radioButton.Name = "rpP1UnknownUnknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("6,531E+011", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,733E-035", bp.DirectR.ToString("E3"));
            Assert.AreEqual("5,771E+034", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("2,653E-047", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("3,769E+046", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("6,531E+011", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("1,531E-012", bp.ReverceLRR.ToString("E3"));
        }

        [TestMethod]
        public void BlendReasonTest()
        {
            Common.Res.Load();
            BlendPresenter.Build(NC.blend_ss, null, null, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason1, BlendPresenter.Reason);

            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");

            #region 2 blend
            Profile smes = profiles.Where(n => n.Name == "Smes").FirstOrDefault();
            BlendPresenter.Build(NC.blend_ss, smes, null, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason2, BlendPresenter.Reason);

            //Не выбраны предполагаемые лица
            BlendPresenter.Build(NC.blend_ks, smes, null, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason2, BlendPresenter.Reason);

            //Не выбрано предполагаемое лицо
            Profile first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            BlendPresenter.Build(NC.blend_ss, smes, first, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason3, BlendPresenter.Reason);
            BlendPresenter.Build(NC.blend_ks, smes, first, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason3, BlendPresenter.Reason);

            //Генотипы лиц должны составлять генотип смеси
            BlendPresenter.Build(NC.blend_ks, smes, first, first, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason4, BlendPresenter.Reason);
            BlendPresenter.Build(NC.blend_ss, smes, first, first, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason4, BlendPresenter.Reason);

            // Генотип предполагаемого лица должен содержаться в генотипе смеси
            Profile second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();
            Profile extendFirst = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            extendFirst.Locuses.Where(n => n.Id == 1).FirstOrDefault().Allelies.Add(new Allele { Id = 2, Name = "7" });
            BlendPresenter.Build(NC.blend_su, smes, extendFirst, second, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason5, BlendPresenter.Reason);
            #endregion

            #region 3 blend

            profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");

            // Не выбран метод расчета 
            smes = profiles.Where(n => n.Name == "smes").FirstOrDefault();
            BlendPresenter.Build(NC.none, smes, null, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason8, BlendPresenter.Reason);

            //Не выбраны предполагаемые лица
            first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            BlendPresenter.Build(NC.blend_sss, smes, first, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason2, BlendPresenter.Reason);
            BlendPresenter.Build(NC.blend_kss, smes, first, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason2, BlendPresenter.Reason);

            //Генотипы лиц должны составлять генотип смеси
            second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();
            Profile third = profiles.Where(n => n.Name == "Face-3").FirstOrDefault();
            BlendPresenter.Build(NC.blend_sss, smes, first, second, second);
            Assert.AreEqual(Common.Res.BlendWindow_Reason4, BlendPresenter.Reason);
            BlendPresenter.Build(NC.blend_kss, smes, first, second, second);
            Assert.AreEqual(Common.Res.BlendWindow_Reason4, BlendPresenter.Reason);

            // Генотип известного и предполагаемого лица должны содержаться в генотипе смеси
            BlendPresenter.Build(NC.blend_ksu, smes, first, null, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason3, BlendPresenter.Reason);
            IEnumerable<Profile> profiles2 = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");
            Profile first2 = profiles2.Where(n => n.Name == "Face-1").FirstOrDefault();
            BlendPresenter.Build(NC.blend_ksu, smes, first, first2, null);
            Assert.AreEqual(Common.Res.BlendWindow_Reason6, BlendPresenter.Reason);

            // Генотип предполагаемого лица должен содержаться в генотипе смеси
            BlendPresenter.Build(NC.blend_suu, smes, first2, first, second);
            Assert.AreEqual(Common.Res.BlendWindow_Reason5, BlendPresenter.Reason);

            // Генотип предполагаемых лиц должены составлять генотип смеси
            BlendPresenter.Build(NC.blend_ssu, smes, first2, null, second);
            Assert.AreEqual(Common.Res.BlendWindow_Reason3, BlendPresenter.Reason);
            BlendPresenter.Build(NC.blend_ssu, smes, first2, first, second);
            Assert.AreEqual(Common.Res.BlendWindow_Reason4, BlendPresenter.Reason);

            #endregion
        }

        [TestMethod]
        public void NotFullBlemdTest()
        {
            // Загркжаем профили из файла Smes 2x Genotypes Table.txt
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Неполная смесь 2х лиц Genotypes Table.txt");

            Profile smes = profiles.Where(n => n.Name == "Ne polnaya cmes").FirstOrDefault();
            Profile first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            Profile second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();

            List<BlendPresenter> bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            Assert.AreEqual("3,011E-016", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("3,321E+015", bp[bp.Count - 1].DirectRR.ToString("E3"));

            // Убираем из Face-1 аллели для локуса CSF1PO
            first.Locuses.Where(n => n.Name == "CSF1PO").FirstOrDefault().Allelies.Clear();
            bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            Assert.AreEqual("2,871E-015", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("3,483E+014", bp[bp.Count - 1].DirectRR.ToString("E3"));

            // Убираем из Face-2 аллели для локуса TH01
            first.Locuses.Where(n => n.Name == "TH01").FirstOrDefault().Allelies.Clear();
            bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            Assert.AreEqual("2,463E-014", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("4,060E+013", bp[bp.Count - 1].DirectRR.ToString("E3"));

        }

        /// <summary>
        /// Если локус из бахы данных не имеет загруженных из файла аллелей, то расчет ведется по значениям def_freq
        /// </summary>
        [TestMethod]
        public void DefaultFreqAlleleTest()
        {
            Common.Res.Load();
            // Загркжаем профили из файла Smes 2x Genotypes Table.txt
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("non_base_allele.txt");

            Profile smes = profiles.Where(n => n.Name == "Ne polnaya cmes").FirstOrDefault();
            Profile first = profiles.Where(n => n.Name == "Face-1").FirstOrDefault();
            Profile second = profiles.Where(n => n.Name == "Face-2").FirstOrDefault();

            List<BlendPresenter> bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            // Assert.AreEqual("3,328E-019", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("3,202E+018", bp[bp.Count - 1].DirectRR.ToString("E3"));
        }
    }
}