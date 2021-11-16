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
        public static ResultFormula c_known_alleged(ComputeRow cr)
        {
            ResultFormula res;
            if (cr.Zero.Count() == 1)// Гомозиготный локус, все аллели от известного лица
                res = UniBlend.Calc(null, cr.Zero, 1);
            else
            {
                // Аллели извесного лица совпадают с аллелями смеси - все аллели от известного лица
                var u = cr.Zero.Except(cr.First, new AlleleIdNameComparer()); ;
                if (u.Count() == 0)
                    res = UniBlend.Calc(null, cr.Zero, 1);
                else
                    res = UniBlend.Calc(u, cr.Zero, 1);
            }
            return res;
        }

        public static ResultFormula c_known_alleged_unknown(ComputeRow cr)
        {
            ResultFormula res;
            var u = cr.Zero.Except(cr.First.Union(cr.Second, new AlleleIdNameComparer()), new AlleleIdNameComparer());
            switch (cr.Zero.Count())
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    res = UniBlend.Calc(null, cr.Zero, 1);
                    break;
                default:
                    if (u.Count() == 0) // Все аллели от известных лиц
                        res = UniBlend.Calc(null, cr.Zero, 1);
                    else
                        res = UniBlend.Calc(u, cr.Zero, 1);
                    break;
            }
            return res;
        }

        public static ResultFormula c_known_alleged_alleged(ComputeRow cr)
        {
            ResultFormula res;
            //  Рх(@ / а); Рх(а / аb) или Px(@ / ab); Рх(а / аbc) или Px(ab/abc); Рх(ab / abcd) или Px(abc/abcd); Px(abc/abcde) или Px(abcd/abcde); Px(abcd/abcdef)
            var u = cr.Zero.Except(cr.First, new AlleleIdNameComparer());
            switch (cr.Zero.Count())
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    res = UniBlend.Calc(null, cr.Zero, 2);
                    break;
                case 2:
                    {
                        if (u.Count() == 0)
                            res = UniBlend.Calc(null, cr.Zero, 2);
                        else
                            res = UniBlend.Calc(u, cr.Zero, 2);
                        break;
                    }
                default:
                    {
                        res = UniBlend.Calc(u, cr.Zero, 2);
                        break;
                    }
            }
            return res;
        }
    }
}
