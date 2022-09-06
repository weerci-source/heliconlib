using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Core.Environment
{
    public class LKey
    {
        public int PId { get; set; }
        public int LId { get; set; }

        public override bool Equals(object obj)
        {
            return obj is LKey key &&
                   PId == key.PId &&
                   LId == key.LId;
        }

        public override int GetHashCode()
        {
            int hashCode = -2015051208;
            hashCode = hashCode * -1521134295 + PId.GetHashCode();
            hashCode = hashCode * -1521134295 + LId.GetHashCode();
            return hashCode;
        }

        public static Boolean operator ==(LKey r1, LKey r2)
        {
            if (ReferenceEquals(r1, r2)) return true;
            if (ReferenceEquals(r2, null)) return false;
            if (ReferenceEquals(r1, null)) return false;
            return r1.PId == r2.PId && r1.LId == r2.LId;
        }

        public static Boolean operator !=(LKey r1, LKey r2)
        {
            if (ReferenceEquals(r1, r2)) return true;
            if (ReferenceEquals(r2, null)) return false;
            if (ReferenceEquals(r1, null)) return false;
            return r1.PId != r2.PId || r1.LId != r2.LId;
        }
    }

    public class LValue
    {
        public double MinFreq { get; set; }
        public bool IsCalc { get; set; }
    }

}
