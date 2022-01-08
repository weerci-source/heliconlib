using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.CommonSet
{
    public static class Pluggers
    {
        /// <summary>
        /// Список методов вычисления 
        /// </summary>
        public static List<IComputeMethod> ComputeMethods { get; set; } = new List<IComputeMethod> ();

        /// <summary>
        /// Список подключенных плагинов
        /// </summary>
        public static List<IHelMenu> HelMenus { get; set; }  = new List<IHelMenu> ();
    }
}
