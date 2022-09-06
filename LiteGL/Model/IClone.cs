using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{
    public interface IClone
    {
        object Clone();
        void CopyTo(object obj);
        string Hash { get; }
    }


    public class CloneCollection<T> : ObservableCollection<T>
    {
        public ObservableCollection<T> CloneFromTo(ObservableCollection<T> clone, ObservableCollection<T> real)
        {
            if (real == null)
                return clone;
            else
            {
                real.Clear();
                foreach (T item in clone)
                    real.Add(item);
                return real;
            }
        }

    }

}
