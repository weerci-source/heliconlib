using Blend;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Blends
{
    /// <summary>
    /// Сводное описание для Blend_Test
    /// </summary>
    [TestClass]
    public class Blend_Test
    {
        ComputeTable ct = new ComputeTable();
        static Project project = Project.Get;
        IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile(@"Blend\Smes 2x Genotypes Table.txt");
        IEnumerable<Profile> profiles3 = Fb.Profile.LoadFromFile(@"Blend\GE-291 Genotypes Table.txt");

        [ClassInitialize()]
        public static void MyClassInitialize(TestContext testContext) 
        {
            project.LoadFromFile(@"Blend\1-2-3_детей_и_1_предполагаемый_родитель_LR.mgc");
        }

        [TestMethod]
        public void Direct_Test()
        {
            IComputeMethod cm = new Direct();
            
            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("5,322E-067", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,879E+066", ct.InvertDirect.ToString("E3"));
        }


        /// <summary>
        /// Смесь 2-х лиц (2 предполагаемых лица)
        /// 1. Вероятность случайного совпадения
        /// 2. Отношение вероятностей
        /// </summary>
        [TestMethod]
        public void AA_Test()
        {
            // P_Test
            IComputeMethod cm = new AA();

            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "Smes");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "Face-2");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("4,298E-041", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,327E+040", ct.InvertDirect.ToString("E3"));

            // LR_Test
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);
            
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,000E+000", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,298E-041", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,327E+040", ct.LR.ToString("E3"));
        }

        /// <summary>
        ///  Смесь 2-х лиц (1 известное + 1 предполагаемое) 
        /// 1. Вероятность случайного совпадения
        /// 2. Отношение вероятностей
        /// </summary>
        [TestMethod]
        public void KA_Test()
        {
            // P_Test
            IComputeMethod cm = new KA();

            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "Smes");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "Face-2");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,221E-026", ct.Direct.ToString("E3"));
            Assert.AreEqual("8,188E+025", ct.InvertDirect.ToString("E3"));

            // LR_Test
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,000E+000", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,221E-026", ct.Reverse.ToString("E3"));
            Assert.AreEqual("8,188E+025", ct.LR.ToString("E3"));
        }

        /// <summary>
        ///   Смесь 2-х лиц (1 предполагаемое + 1 неизвестное)
        /// </summary>
        [TestMethod]
        public void AU_Test()
        {
            // LR_Test
            IComputeMethod cm = new AU();

            cm.Profiles[0].Profile = profiles.FirstOrDefault(n => n.Name == "Smes");
            cm.Profiles[1].Profile = profiles.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles.FirstOrDefault(n => n.Name == "Face-2");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,221E-026", ct.Direct.ToString("E3"));
            Assert.AreEqual("4,298E-041", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,841E+014", ct.LR.ToString("E3"));
        }

        /// <summary>
        ///  Смесь 3-х лиц: 3 предполагаемых лица
        /// </summary>
        [TestMethod]
        public void AAA_Test()
        {
            // P_Test
            IComputeMethod cm = new AAA();

            cm.Profiles[0].Profile = profiles3.FirstOrDefault(n => n.Name == "smes");
            cm.Profiles[1].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-2");
            cm.Profiles[3].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-3");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("2,653E-047", ct.Direct.ToString("E3"));
            Assert.AreEqual("3,769E+046", ct.InvertDirect.ToString("E3"));

            // LR_Test
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,000E+000", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,653E-047", ct.Reverse.ToString("E3"));
            Assert.AreEqual("3,769E+046", ct.LR.ToString("E3"));
        }

        /// <summary>
        /// Смесь 3-х лиц: 1 известное + 2 предполагаемых
        /// </summary>
        [TestMethod]
        public void KAA_Test()
        {
            // P_Test
            IComputeMethod cm = new KAA();

            cm.Profiles[0].Profile = profiles3.FirstOrDefault(n => n.Name == "smes");
            cm.Profiles[1].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-2");
            cm.Profiles[3].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-3");

            cm.Compute(ct);
            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,733E-035", ct.Direct.ToString("E3"));
            Assert.AreEqual("5,771E+034", ct.InvertDirect.ToString("E3"));

            // LR_Test
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,000E+000", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,733E-035", ct.Reverse.ToString("E3"));
            Assert.AreEqual("5,771E+034", ct.LR.ToString("E3"));
        }

        /// <summary>
        /// Смесь 3-х лиц: 1 известное + 1 предполагаемое + 1 неизвестное
        /// </summary>
        [TestMethod]
        public void KAU_Test()
        {
            // LR_Test
            IComputeMethod cm = new KAU();

            cm.Profiles[0].Profile = profiles3.FirstOrDefault(n => n.Name == "smes");
            cm.Profiles[1].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-2");
            cm.Profiles[3].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-3");
            
            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,609E-021", ct.Direct.ToString("E3"));
            Assert.AreEqual("1,733E-035", ct.Reverse.ToString("E3"));
            Assert.AreEqual("2,083E+014", ct.LR.ToString("E3"));
        }

        /// <summary>
        /// Смесь 3-х лиц: 1 предполагаемое + 2 неизвестных
        /// </summary>
        [TestMethod]
        public void AUU_Test()
        {
            // LR_Test
            IComputeMethod cm = new AUU();

            cm.Profiles[0].Profile = profiles3.FirstOrDefault(n => n.Name == "smes");
            cm.Profiles[1].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-2");
            cm.Profiles[3].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-3");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("1,733E-035", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,653E-047", ct.Reverse.ToString("E3"));
            Assert.AreEqual("6,531E+011", ct.LR.ToString("E3"));
        }

        /// <summary>
        /// Смесь 3-х лиц: 2 предполагаемых + 1 неизвестное
        /// </summary>
        [TestMethod]
        public void AAU_Test()
        {
            // LR_Test
            IComputeMethod cm = new AAU();

            cm.Profiles[0].Profile = profiles3.FirstOrDefault(n => n.Name == "smes");
            cm.Profiles[1].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-1");
            cm.Profiles[2].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-2");
            cm.Profiles[3].Profile = profiles3.FirstOrDefault(n => n.Name == "Face-3");

            ComputeCommon.SetOptions(cm, ComputeOptionType.LR);
            ct.Clear();
            cm.Compute(ct);

            Assert.AreEqual(0, ct.Reason.Count());
            Assert.AreEqual("3,609E-021", ct.Direct.ToString("E3"));
            Assert.AreEqual("2,653E-047", ct.Reverse.ToString("E3"));
            Assert.AreEqual("1,360E+026", ct.LR.ToString("E3"));
        }
    }
}
