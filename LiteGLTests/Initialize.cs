using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGLTests
{
    [TestClass]
    public class Initialize
    {
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            Common.Res.Load();
            PEnviron.Load();
        }
    }

}
