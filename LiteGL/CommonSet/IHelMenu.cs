using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.CommonSet
{
    /// <summary>
    /// A menu item that is loaded by the plugin into the main application. 
    /// Name - the name of the top level of the menu, if the names from different plugins match , the final menu is mixed. 
    /// MenuItems - the functionality of the plugin, which are grouped in one place in the final menu
    /// </summary>
    public interface IHelMenu
    {
        /// <summary>
        /// Name's of top level menu. If this name is exist in final menu then this menu imbeded in existing. 
        /// If name not exist in final - create new top level menu object
        /// </summary>
        string Name { get; }

        /// <summary>
        /// A list of menu items that the user can call when working with the plugin
        /// </summary>
        Menu Menu { get; }

        /// <summary>
        /// Кнопока быстрого доступа
        /// </summary>
        Button Button { get; }

        /// <summary>
        /// Желательное расположение пункта меню и кнопки доступа в итоговом списке действий
        /// </summary>
        int Ord { get; }

        /// <summary>
        /// Комманда связанная с меню
        /// </summary>
        ICommand Command { get; }

        /// <summary>
        /// Интерфейс для вызова метода реализованого в плагине
        /// </summary>
        PlugCallback PlugCallback { get; }
    }

}
