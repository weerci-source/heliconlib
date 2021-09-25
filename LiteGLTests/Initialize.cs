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
            //C:\temp\helicon\LiteGLTests\bin\no_access
            File.Copy(@"C:\temp\helicon\LiteGL\hel.res", @"C:\temp\helicon\LiteGLTests\bin\no_access\hel.res", true);
            File.Copy(@"C:\temp\helicon\LiteGL\bin\no_access\plugs\Blend\Blend.dll", @"C:\temp\helicon\LiteGLTests\bin\no_access\plugs\Blend.dll", true);
        }
    }










}
