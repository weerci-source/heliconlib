using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.CommonSet
{
    public class PlugCallback
    {
        public virtual string GetString(object obj) { return string.Empty; }
        public virtual double GetDouble(object obj) { return 0; }
        public virtual int GetInt(object obj) { return 0; }
        public virtual object GetObject(object obj) { return null; }
    }
}
