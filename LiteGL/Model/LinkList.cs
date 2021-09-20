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
                foreach (ObservableCollection<T> item in items)
                {
                    int ii = 0;
                    for (int i = 0; i < item.Count; i++)
                        ii += comparer.Compare(r, item[i]) > 0 ? 1 : 0;

                    item.Insert(ii, r);
                }
            };

            if (s != null)
                foreach (ObservableCollection<T> item in items)
                    item.Remove(s);
        }
    }
}
