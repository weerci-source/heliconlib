using Blend;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGLTests.ViewModels
{
    [TestClass()]
    public class BlendVmTest
    {
        private CompositionContainer _container;

        [ImportMany(typeof(IComputeMethod))]
        private IEnumerable<Lazy<IComputeMethod>> _pluggers;

        public ObservableCollection<IComputeMethod> RelativePlugs { get; set; } = new ObservableCollection<IComputeMethod>();
        public ObservableCollection<IComputeMethod> BlendPluggs { get; set; } = new ObservableCollection<IComputeMethod>();

        [TestInitialize()]
        public void Init()
        {
            string[] connectors = Directory.GetDirectories(@"C:\temp\helicon\LiteGL\bin\no_access\plugs");
            AggregateCatalog catalog = new AggregateCatalog();

            connectors.ToList().ForEach(connect => catalog.Catalogs.Add(new DirectoryCatalog(connect)));
            _container = new CompositionContainer(catalog);
            _container.ComposeParts(this);

            foreach (Lazy<IComputeMethod> plug in _pluggers)
                if (ComputeCommon.IsBlend(plug.Value))
                    BlendPluggs.Add(plug.Value);
                else
                    RelativePlugs.Add(plug.Value);

        }

        [TestMethod()]
        public void LoadTest()
        {
            IEnumerable<Profile> profiles = Fb.Profile.LoadFromFile("Smes 2x Genotypes Table.txt");
            BlendVM bvm = new BlendVM(profiles, BlendPluggs);

        }
    }
}
