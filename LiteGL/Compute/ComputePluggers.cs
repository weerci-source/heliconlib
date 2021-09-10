using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Compute
{
    public static class ComputePluggers
    {
        public static List<IComputeMethod> RelativePlugs { get; set; } = new List<IComputeMethod>();
        public static List<IComputeMethod> BlendPluggs { get; set; } = new List<IComputeMethod>();

        public static int Count => RelativePlugs.Count + BlendPluggs.Count;
    }
}
