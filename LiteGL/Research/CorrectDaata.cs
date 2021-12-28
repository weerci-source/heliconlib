using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Research
{
    /// <summary>
    /// Класс корректировки данных  в зависимости от выбранных условий расчета
    /// </summary>
    public static class CorrectData
    {
        public static void Pmin(List<Profile> profiles)
        {
            foreach (var p in profiles)
                if (p != null)
                    foreach (var l in p.Locuses)
                        if (l != null)
                            foreach (var a in l.Allelies)
                                if (a != null && a.Id != 0)
                                    if (a.Freq < l.MinFreq)
                                        a.Freq = l.MinFreq;
        }

        public static void PminEx(ObservableCollection<ComputeProfile> profiles)
        {
            foreach (ComputeProfile p in profiles)
                if (p != null)
                    foreach (Locus l in p.Profile.Locuses)
                        if (l != null)
                            foreach (Allele a in l.Allelies)
                                if (a != null)
                                    if (a.Freq < l.MinFreq)
                                        a.Freq = l.MinFreq;
        }
    }
}
