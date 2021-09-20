using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace LiteGL.CommonSet
{
    public class MenuBuilder
    {
        public static void MixMenu(Menu mainMenu, IHelMenu plugMenu)
        {
            if (mainMenu == null || plugMenu == null)
                return;

            IEnumerable<MenuItem> mainItems = mainMenu.Items.OfType<MenuItem>();

            foreach (MenuItem item in plugMenu.Menu.Items.OfType<MenuItem>().ToList())
            {
                MenuItem parent = mainItems.FirstOrDefault(n => n.Name.ToString() == item.Name.ToString());
                plugMenu.Menu.Items.Remove(item);

                if (parent == null)
                {
                    mainMenu.Items.Insert(mainMenu.Items.Count - 1, item);
                }
                else // Add as subitem
                {
                    MenuItem subItem = (MenuItem)item.Items[0];
                    item.Items.Remove(subItem);

                    MenuItem ifExist = parent.Items.OfType<MenuItem>().FirstOrDefault(n => n.Name == subItem.Name.ToString());

                    if (ifExist != null)
                    {
                        int idx = parent.Items.IndexOf(ifExist);
                        parent.Items.Remove(ifExist);
                        parent.Items.Insert(idx, subItem);
                    }
                    else
                        parent.Items.Insert(parent.Items.Count - 1, subItem);
                }
            }
        }

        public static void MixButton(DockPanel dpActions, IHelMenu plugMenu)
        {
            if (plugMenu.Button == null)
                return;

            IEnumerable<Button> buttons = dpActions.Children.OfType<Button>();
            for (int i = 0; i < buttons.Count(); i++)
            {
                if (plugMenu.Button.Name == buttons.ElementAt(i).Name)
                {
                    dpActions.Children.Remove(buttons.ElementAt(i));
                    dpActions.Children.Insert(i, plugMenu.Button);
                }
                else
                    dpActions.Children.Add(plugMenu.Button);
            }
        }
    }
}
