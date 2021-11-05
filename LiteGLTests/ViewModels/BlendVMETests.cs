using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Research;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace LiteGL.ViewModels.Tests
{
    [TestClass()]
    public class BlendVMETests
    {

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
            Assert.AreEqual("1,182E+041", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("8,462E-042", bp.DirectR.ToString("E3"));
            Assert.AreEqual("1,182E+041", bp.DirectRR.ToString("E3"));

            // Смесь двух лиц: одно известное, одно предполагаемое
            radioButton.Name = "rbKnownP1";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("7,990E+026", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,252E-027", bp.DirectR.ToString("E3"));
            Assert.AreEqual("7,990E+026", bp.DirectRR.ToString("E3"));

            // Смесь двух лиц: одно предполагаемое, одно неизвестное
            radioButton.Name = "rbP1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,479E+014", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("6,761E-015", bp.ReverceLRR.ToString("E3"));
            Assert.AreEqual("1,252E-027", bp.DirectR.ToString("E3"));
            Assert.AreEqual("7,990E+026", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("8,462E-042", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("1,182E+041", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("1,479E+014", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("6,761E-015", bp.ReverceLRR.ToString("E3"));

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
            Assert.AreEqual("5,380E+045", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,859E-046", bp.DirectR.ToString("E3"));
            Assert.AreEqual("5,380E+045", bp.DirectRR.ToString("E3"));

            // Смесь трех лиц. Одно известное и два предполагаемых лица
            radioButton.Name = "rbKnownP1P";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem; 
            Assert.AreEqual("6,806E+033", bp.DirectRR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,469E-034", bp.DirectR.ToString("E3"));
            Assert.AreEqual("6,806E+033", bp.DirectRR.ToString("E3"));

            // Смесь трех лиц. Одно известное и одно предполагаемое, одно неизвестное
            radioButton.Name = "rpKnownP1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,109E+014", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,629E-020", bp.DirectR.ToString("E3"));
            Assert.AreEqual("6,139E+019", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("1,469E-034", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("6,806E+033", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("1,109E+014", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("9,020E-015", bp.ReverceLRR.ToString("E3"));

            // Смесь трех лиц. Два предполагаемых, одно неизвестное
            radioButton.Name = "rpP1P1Unknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("8,764E+025", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,629E-020", bp.DirectR.ToString("E3"));
            Assert.AreEqual("6,139E+019", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("1,859E-046", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("5,380E+045", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("8,764E+025", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("1,141E-026", bp.ReverceLRR.ToString("E3"));

            // Смесь трех лиц. Одно предполагаемое, два неизвестных
            radioButton.Name = "rpP1UnknownUnknown";
            blendVM.SelectMethod.Execute(radioButton);
            blendVM.PresenterView.MoveCurrentToLast();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("7,905E+011", bp.ReverceLR.ToString("E3"));
            blendVM.PresenterView.MoveCurrentToPrevious();
            bp = (BlendPresenter)blendVM.PresenterView.CurrentItem;
            Assert.AreEqual("1,469E-034", bp.DirectR.ToString("E3"));
            Assert.AreEqual("6,806E+033", bp.DirectRR.ToString("E3"));
            Assert.AreEqual("1,859E-046", bp.ReverceR.ToString("E3"));
            Assert.AreEqual("5,380E+045", bp.ReverceRR.ToString("E3"));
            Assert.AreEqual("7,905E+011", bp.ReverceLR.ToString("E3"));
            Assert.AreEqual("1,265E-012", bp.ReverceLRR.ToString("E3"));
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
            Assert.AreEqual("1,341E-016", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("7,454E+015", bp[bp.Count - 1].DirectRR.ToString("E3"));

            // Убираем из Face-1 аллели для локуса CSF1PO
            first.Locuses.Where(n => n.Name == "CSF1PO").FirstOrDefault().Allelies.Clear();
            bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            Assert.AreEqual("1,221E-015", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("8,191E+014", bp[bp.Count - 1].DirectRR.ToString("E3"));

            // Убираем из Face-2 аллели для локуса TH01
            first.Locuses.Where(n => n.Name == "TH01").FirstOrDefault().Allelies.Clear();
            bp = BlendPresenter.Build(NC.blend_ss, smes, first, second, null);
            Assert.AreEqual("9,976E-015", bp[bp.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("1,002E+014", bp[bp.Count - 1].DirectRR.ToString("E3"));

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
            Assert.AreEqual("3,004E+018", bp[bp.Count - 1].DirectRR.ToString("E3"));
        }

        /// <summary>
        /// Issue #117
        /// В настройках добавить "галочку" с подписью " Приоритет Рmin"
        /// По умолчанию "галка" стоит"
        /// Если галка стоит, то при расчетах, если у аллеля из БД установлена частота меньшая, чем Рмин, то используется значение Рмин.
        /// Если "галка" снята, то при расчетах известных аллелей из БД используются те частоты, которые внесены в БД, не зависимо от того, меньше ли они Рмин или нет.
        /// </summary>
        [TestMethod]
        public void MinFreqAlleleTest()
        {
            Common.Res.Load();

            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");

            Profile smes = profiles.Where(n => n.Name == "Smes").FirstOrDefault();
            smes.Locuses[0].Allelies[0].Freq = 0.0001;
            Profile sled1 = profiles.Where(n => n.Name == "sled-1").FirstOrDefault();
            Profile sled2 = profiles.Where(n => n.Name == "sled-2").FirstOrDefault();

            // Устанавливаем расчет с приоритетом P min
            Common.Settings.Pmin = true;
            List<BlendPresenter> res = BlendPresenter.Build(NC.blend_ss, smes, sled1, sled2, null);
            Assert.AreEqual("2,510E-044", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("3,985E+043", res[res.Count - 1].DirectRR.ToString("E3"));

            // Устанавливаем расчет с приоритетом для частот из базы
            Common.Settings.Pmin = false;
            res = BlendPresenter.Build(NC.blend_ss, smes, sled1, sled2, null);
            Assert.AreEqual("3,570E-045", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("2,801E+044", res[res.Count - 1].DirectRR.ToString("E3"));
        }

        /// <summary>
        /// Check 6 alleies issue 19 https://gitlab.com/weerci/heliconlib/-/issues
        /// </summary>
        [TestMethod]
        public void SixAlleleTest()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");

             profiles = Fb.Profile.LoadFromFile("958.txt");
            var cnt = profiles.First(n => n.Name == "958").Locuses.First(n=>n.Name == "D12S391").Allelies.Count();

            Assert.AreEqual(6, cnt);
        }

    }
}