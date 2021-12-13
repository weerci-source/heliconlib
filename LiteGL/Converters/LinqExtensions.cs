using HLibCore.Models;
using LiteGL.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Converters
{
    public static class LinqExtensions
    {
        /// <summary>
        /// LINQ extension for sorting population
        /// </summary>
        public static ObservableCollection<Population> PopulationOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Population>(((IEnumerable<Population>)source).OrderBy(n => n, new SortPopulationLinq()));
        }

        public static ObservableCollection<Profile> ProfileOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Profile>(((IEnumerable<Profile>)source).OrderBy(n => n, new SortProfileLinq()));
        }

        public static ObservableCollection<Locus> LocusOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Locus>(((IEnumerable<Locus>)source).OrderBy(n => n, new SortLocusesLinq()));
        }
        
        /// <summary>
        /// LINQ extension for sorting synonym
        /// </summary>
        public static ObservableCollection<Synonym> SynonymOrder<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<Synonym>(((IEnumerable<Synonym>)source).OrderBy(n => n, new SortSynonymLinq()));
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
