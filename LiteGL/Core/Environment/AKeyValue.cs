using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Core.Environment
{

    public class AKey
    {
        public int PId { get; set; }
        public int LId { get; set; }
        public int AId { get; set; }

        public override bool Equals(object obj)
        {
            return obj is AKey key && PId == key.PId && LId == key.LId && AId == key.AId;
        }

        public override int GetHashCode()
        {
            int hashCode = -1742011885;
            hashCode = hashCode * -1521134295 + PId.GetHashCode();
            hashCode = hashCode * -1521134295 + LId.GetHashCode();
            hashCode = hashCode * -1521134295 + AId.GetHashCode();
            return hashCode;
        }

        public static Boolean operator ==(AKey r1, AKey r2)
        {
            if (ReferenceEquals(r1, r2)) return true;
            if (ReferenceEquals(r2, null)) return false;
            if (ReferenceEquals(r1, null)) return false;
            return r1.PId == r2.PId && r1.LId == r2.LId && r1.AId == r2.AId;
        }

        public static Boolean operator !=(AKey r1, AKey r2)
        {
            if (ReferenceEquals(r1, r2)) return true;
            if (ReferenceEquals(r2, null)) return false;
            if (ReferenceEquals(r1, null)) return false;
            return r1.PId != r2.PId || r1.LId != r2.LId || r1.AId != r2.AId;
        }
    }

    public class AValue
    {
        public double Freq { get; set; }
        public bool Unknown { get; set; }
    }
}
