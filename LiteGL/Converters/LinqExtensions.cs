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

    }
}
