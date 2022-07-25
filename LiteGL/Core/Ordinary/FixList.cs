using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace LIteGL.Core.Ordinary
{
    public class FixList
    {
        private readonly ListView _List;
        private object _Obj;
        private readonly Dispatcher _Dis;

        /// <summary>
        /// Правка давнего косяка элемента ListView -> если удаляется элемент списка, то при нажатии клавиш вверх вниз на 
        /// курсор позиционируется на первый элемент
        /// https://stackoverflow.com/questions/7363777/arrow-keys-dont-work-after-programmatically-setting-listview-selecteditem/7364949#7364949
        /// </summary>
        public FixList(ListView list, object obj, Dispatcher dis)
        {
            _List = list;
            _Obj = obj;
            _Dis = dis;
        }

        public void ReBound(object obj)
        {
            _List.ItemContainerGenerator.StatusChanged += obj_StatusChanged;
            _Obj = obj;
        }

        private void obj_StatusChanged(object sender, EventArgs e)
        {
            if (_List.ItemContainerGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
            {
                _List.ItemContainerGenerator.StatusChanged -= obj_StatusChanged;
                _Dis.BeginInvoke(
                    DispatcherPriority.Input,
                    new Action(() =>
                    {
                        var uielt = (UIElement)_List.ItemContainerGenerator.ContainerFromItem(_Obj);
                        if (uielt != null)
                            uielt.Focus();
                    }));
            }
        }

    }
}
