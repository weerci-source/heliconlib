using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using lc = LiteGL.Compute;

namespace Relative
{
    public static class CommonMethods
    {
        /// <summary>
        /// Ребенок и один предполагаемый родитель, прямой метод расчета
        /// </summary>
        /// <param name="row"></param>
        public static void CA_D(ComputeRow row)
        {
            /*  
               N   |   Ребенок(C)  |   Родитель(R) |   Формула 
               1   |   aa          |   an          |   pa*(2 – pa)       
               2   |   ab          |   an или bn   | (pa+pb)*(2-(pa+pb)) 
            */
            Allele a = row.Zero.ElementAt(0);
            double res;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.P_GA_MUT(a, row.Locus.Mutant, out res) : ComputeOut.P_GA(a, out res);
                row.DirectResult = res;
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Take(1).Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);
            }
            else // Локус гетерозиготный
            {
                row.DirectFormula = row.IsMutant ? ComputeOut.P_AB_MUT(a, row.Zero.ElementAt(1), row.Locus.Mutant, out res)
                    : ComputeOut.P_AB(a, row.Zero.ElementAt(1), out res);
                row.DirectResult = res;
                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);
            }
        }

        /// <summary>
        /// Отношение вероятностей для метода расчета - Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="row"></param>
        public static void CA_R(ComputeRow row)
        {
            /*  Методичка стр. 57.
             *  Две гипотезы:
             *  1. Родителями являются предполагаемый родитель и неизвестное лицо
             *  2. Родителями являются два неизвестных лица
                
                aa  | an    | pa(2 – pa)                    | (pa(2 – pa))^2
                ab  | an    | pb(2 – pb)                    | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb
                ab  | ab    | (pa + pb) × (2 – (pa + pb))   | 2pa(2 – pa) × pb(2 – pb) – 2pa pb × 2pa pb

            */
            double pa = row.Zero.ElementAt(0).Freq;
            double pb = row.Zero.Count() > 1 ? row.Zero.ElementAt(1).Freq : 1;

            if (row.Zero.Count() == 1) // Гомозиготный локус - все аллели от известного лица
            {
                row.DirectResult = row.IsMutant ? pa * (2 - pa) * row.Locus.Mutant : pa * (2 - pa);
                row.DirectFormula = row.IsMutant ?
                    ComputeOut.CAP_MUT(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf)
                    : ComputeOut.CAP(row.Zero.ElementAt(0), null, lc.OutFormat.Rtf);

                row.ReversResult = Math.Pow(pa * (2 - pa), 2);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), null);

                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Take(1).Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.Take(1).ToArray(), lc.OutFormat.Rtf);

            }
            else // Локус гетерозиготный
            {
                if (row.IsMutant)
                {
                    row.DirectResult = (pa + pb) * (2 - (pa + pb)) * row.Locus.Mutant;
                    row.DirectFormula = ComputeOut.CAP_MUT(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                }
                else
                {
                    List<Allele> difs = row.Zero.Except(row.First, new AlleleNameComparer()).ToList();
                    if (difs.Count() == 0)
                    {
                        // Гетерозиготные  аллели у родителя и ребенка совпадают
                        row.DirectResult = (pa + pb) * (2 - (pa + pb));
                        row.DirectFormula = ComputeOut.CAP(row.Zero.ElementAt(0), row.Zero.ElementAt(1), lc.OutFormat.Rtf);
                    }
                    else
                    {
                        row.DirectResult = difs[0].Freq * (2 - difs[0].Freq);
                        row.DirectFormula = ComputeOut.CAP(difs[0], null, lc.OutFormat.Rtf);
                    }
                }

                row.ReversResult = 2 * pa * (2 - pa) * pb * (2 - pb) - (2 * pa * pb * 2 * pa * pb);
                row.ReversFormula = ComputeOut.CAP_R(row.Zero.ElementAt(0), row.Zero.ElementAt(1));

                row.Freq = row.IsMutant ?
                    ComputeOut.Freq(row.Zero.Concat(new List<Allele> { new Allele { Name = PluggersRes.p_mut, Freq = row.Locus.Mutant } }).ToArray(), lc.OutFormat.Rtf)
                    : ComputeOut.Freq(row.Zero.ToArray(), lc.OutFormat.Rtf);

            }
        }

    }
}
