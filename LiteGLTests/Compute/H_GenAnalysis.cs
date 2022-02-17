using LiteGL.Compute;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Relative;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LiteGLTests.Compute
{
    [TestClass]
    public class H_GenAnalysis
    {
        /// <summary>
        /// Если выбран метод с мутациями анализ должен его пропустить
        /// </summary>
        [TestMethod]
        public void CheckMutationTest()
        {
            ComputeTable ct = new ComputeTable();
            IComputeMethod cm = new ThreeChildAlleged();
            Project project = Project.Get;

            project.Clear();
            project.LoadFromFile("RelativeFiles\\1-2-3_детей_и_1_предполагаемый_родитель_LR.mgc");

            cm.Profiles[0].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-1");
            cm.Profiles[1].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-2");
            cm.Profiles[2].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Ребенок-3");
            cm.Profiles[3].Profile = project.Profiles.FirstOrDefault(n => n.Name == "Родитель");

            cm.Compute(ct);

            Assert.IsFalse(ct.Reason == string.Empty);
            
        }
    }
}
