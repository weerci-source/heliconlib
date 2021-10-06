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

        public static void c_known_alleged_unknown(ComputeRow cr)
        {
            var u = cr.BlendAllelies.Except(cr.FirstAllelies.Union(cr.SecondAllelies, new AlleleIdNameComparer()), new AlleleIdNameComparer());
            switch (cr.BlendAllelies.Count())
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 1);
                    break;
                default:
                    if (u.Count() == 0) // Все аллели от известных лиц
                        cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 1);
                    else
                        cr.ResultFormula = UniBlend.Calc(u, cr.BlendAllelies, 1);
                    break;
            }

        }

        public static void c_known_alleged_alleged(ComputeRow cr)
        {
            //  Рх(@ / а); Рх(а / аb) или Px(@ / ab); Рх(а / аbc) или Px(ab/abc); Рх(ab / abcd) или Px(abc/abcd); Px(abc/abcde) или Px(abcd/abcde); Px(abcd/abcdef)
            var u = cr.BlendAllelies.Except(cr.FirstAllelies, new AlleleIdNameComparer());
            switch (cr.BlendAllelies.Count())
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 2);
                    break;
                case 2:
                    {
                        if (u.Count() == 0)
                            cr.ResultFormula = UniBlend.Calc(null, cr.BlendAllelies, 2);
                        else
                            cr.ResultFormula = UniBlend.Calc(u, cr.BlendAllelies, 2);
                        break;
                    }
                default:
                    {
                        cr.ResultFormula = UniBlend.Calc(u, cr.BlendAllelies, 2);
                        break;
                    }
            }
        }
    }
}
