using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{
    public class VersionDb
    {
        /// <summary>
        /// Версия базы данных
        /// </summary>
        public int Ver { get; set; }

        /// <summary>
        /// Hash-код программы
        /// </summary>
        public string Src { get; set; }
    }
}
