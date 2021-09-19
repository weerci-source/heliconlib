using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Model
{
    public class LinkList<T>
    {

        public LinkList(IEnumerable<T> ts)
        {
            _Items = new List<ObservableCollection<T>>
            {
                new ObservableCollection<T>(ts),
                new ObservableCollection<T>(ts),
                new ObservableCollection<T>(ts),
                new ObservableCollection<T>(ts),
                new ObservableCollection<T>(ts)
            };
        }

        private List<ObservableCollection<T>> _Items { get; set; }

        public ObservableCollection<T> this[int idx]
        {
            get
            {
                return _Items[idx];
            }
        }

        /// <summary>
        /// Select element and remove this from all observable collection expected current
        /// </summary>
        /// <param name="idx">Index curretn collection</param>
        /// <param name="r">If the selected item exists it is added to the lists of all collections</param>
        /// <param name="s">Becomes the selected item and is removed from the available items lists</param>
        public void Select(int idx, T r, T s, IComparer<T> comparer = null)
        {
            IEnumerable<ObservableCollection<T>> items = _Items.Where(n => n != _Items[idx]);
           
            if (r != null)
            {
                int i = 0;
                if (comparer != null && items.ElementAt(0).Count > 0)
                {
                    foreach (var item in items.ElementAt(0))
                        i += comparer.Compare(r, item) > 0 ? 1 : 0;
                }
                foreach (ObservableCollection<T> item in items)
                    item.Insert(i, r);
            };

            if (s != null)
                foreach (ObservableCollection<T> item in items)
                    item.Remove(s);
        }
    }
}
