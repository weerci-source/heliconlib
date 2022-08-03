using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIteGL.Core.MVVM
{
    /// <summary>
    /// A class for passing messages from view model to view
    /// </summary>
    public class InteractionMsg
    {
        /// <summary>
        /// Name of interaction message
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Parameter first
        /// </summary>
        public object obj1 { get; set; }
        /// <summary>
        /// Parameter second
        /// </summary>
        public object obj2 { get; set; }
    }
}