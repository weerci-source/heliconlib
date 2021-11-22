using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Converters
{
    public static class LinqExtensions
    {
        public static ObservableCollection<Profile> ProfileOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Profile>(((IEnumerable<Profile>)source).OrderBy(n => n, new SortProfileLinq()));
        }

        public static ObservableCollection<Locus> LocusOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Locus>(((IEnumerable<Locus>)source).OrderBy(n => n, new SortLocusesLinq()));
        }
        
        /// <summary>
        /// LINQ extension for sorting alleles
        /// </summary>
        public static ObservableCollection<Allele> AlleleOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Allele>(((IEnumerable<Allele>)source).OrderBy(n => n, new SortAlleleLinq()));
        }
    }
}
