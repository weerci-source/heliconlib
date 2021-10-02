using LiteGL.Compute;
using LiteGL.Model;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blend
{
    public static class UniCalc
    {
        public static void c_known_alleged(ComputeRow cr)
        {
            if (cr.BlendAllelies.Count() == 1)// Гомозиготный локус, все аллели от известного лица
                cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 1);
            else
            {
                // Аллели извесного лица совпадают с аллелями смеси - все аллели от известного лица
                var u = cr.BlendAllelies.Except(cr.FirstAllelies, new AlleleIdNameComparer()); ;
                if (u.Count() == 0)
                    cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 1);
                else
                    cr.ResultFormula = UniBlend.Calc(u, cr.BlendAllelies, 1);
            }
        }
    }
}
