using LiteGL.CommonSet;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Model
{
    public class LinkList<T> : BaseNotify
    {
        private List<ObservableCollection<T>> _Items { get; set; }
        public ObservableCollection<T> Currents { get; private set; }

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

            Currents = new ObservableCollection<T>
            {
                default,
                default,
                default,
                default,
                default,
            };
        }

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
        /// <param name="removed">If the selected item exists it is added to the lists of all collections</param>
        /// <param name="added">Becomes the selected item and is removed from the available items lists</param>
        public void Select(int idx, T removed, T added, IComparer<T> comparer = null)
        {
            IEnumerable<ObservableCollection<T>> items = _Items.Where(n => n != _Items[idx]);
           
            if (removed != null)
            {
                foreach (ObservableCollection<T> item in items)
                {
                    int ii = 0;
                    for (int i = 0; i < item.Count; i++)
                        ii += comparer.Compare(removed, item[i]) > 0 ? 1 : 0;

                    item.Insert(ii, removed);
                }
            };

            if (added != null)
            {
                foreach (ObservableCollection<T> item in items)
                    item.Remove(added);
                Currents[idx] = added;
            }
            else
                Currents[idx] = default;
        }
    
        public void Remove(T removed, IComparer<T> comparer = null)
        {
            if (removed != null)
            {
                foreach (ObservableCollection<T> item in _Items)
                {
                    int ii = 0;
                    for (int i = 0; i < item.Count; i++)
                        ii += comparer.Compare(removed, item[i]) > 0 ? 1 : 0;

                    item.Insert(ii, removed);
                }
            };
        }
    
    }
}
