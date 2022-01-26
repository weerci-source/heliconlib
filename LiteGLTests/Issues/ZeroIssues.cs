using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Research;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGLTests.Issues
{
    /// <summary>
    /// Баги на момент создания класса тестов для отслеживания багов
    /// </summary>
    [TestClass()]
    public class H_ZeroIssuesTest
    {
        /// <summary>
        /// Check 6 alleies issue 19 https://gitlab.com/weerci/heliconlib/-/issues
        /// </summary>
        [TestMethod]
        public void SixAlleleTest()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("GE-291 Genotypes Table.txt");

            profiles = Fb.Profile.LoadFromFile("958.txt");
            var cnt = profiles.First(n => n.Name == "958").Locuses.First(n => n.Name == "D12S391").Allelies.Count();

            Assert.AreEqual(6, cnt);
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
            #region Метод расчета для LR

            Common.Res.Load();

            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");

            Profile smes = profiles.Where(n => n.Name == "Smes").FirstOrDefault();
            smes.Locuses[0].Allelies[0].Freq = 0.0001;
            Profile sled1 = profiles.Where(n => n.Name == "sled-1").FirstOrDefault();
            Profile sled2 = profiles.Where(n => n.Name == "sled-2").FirstOrDefault();

            // Устанавливаем расчет с приоритетом P min
            Common.Settings.Pmin = true;
            List<BlendPresenter> res = BlendPresenter.Build(NC.blend_ss, smes, sled1, sled2, null);
            Assert.AreEqual("6,024E-044", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("1,660E+043", res[res.Count - 1].DirectRR.ToString("E3"));

            // Устанавливаем расчет с приоритетом для частот из базы
            Common.Settings.Pmin = false;
            res = BlendPresenter.Build(NC.blend_ss, smes, sled1, sled2, null);
            Assert.AreEqual("2,005E-044", res[res.Count - 1].DirectR.ToString("E3"));
            Assert.AreEqual("4,987E+043", res[res.Count - 1].DirectRR.ToString("E3"));
            #endregion

        }
    }
}
