using LiteGL.Data;
using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace LiteGL.CommonSet
{
    public class CommonRouting
    {
        private static readonly object syncRoot = new Object();
        private static CommonRouting _CommonRouting;
        public static CommonRouting Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_CommonRouting == null)
                        _CommonRouting = new CommonRouting();
                }
                return _CommonRouting;
            }
        }

        /// <summary>
        /// Формирует правильную строку фильтров для отображения в диалоге открытия файлов
        /// </summary>
        /// <param name="arr">Список расширений файлов, по которым нужно фильтровать</param>
        /// <returns></returns>
        public string GetFilterForFiles(List<string> filters)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string item in filters)
                sb.Append($"{item} files (*.{item})|*.{item}|");

            sb.Append("All files (*.*)|*.*");
            return sb.ToString();
        }

        /// <summary>
        /// For string array get value is index in array and get "" if index of array
        /// </summary>
        /// <param name="array">String array from which to get the values </param>
        /// <param name="idx">Index of value</param>
        /// <returns>Value of array by index</returns>
        public string GetStrOfArray(string[] array, int idx)
        {
            return idx > array.Length - 1 ? "" : array[idx];
        }

        /// <summary>
        /// Возвращает строку, в которой точки или запятые заменены на decimal separator из системных установок
        /// </summary>
        /// <param name="decimalStr"></param>
        /// <returns></returns>
        public string ToDecimalStr(string decimalStr)
        {
            return new Regex(@"\.|\,").Replace(decimalStr, CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
        }

        /// <summary>
        /// Устанавливает правильный путь к базе данных
        /// </summary>
        /// <param name="domainBase"></param>
        /// <returns></returns>
        public string CheckDomainBase(string domainBase)
        {
            return domainBase[domainBase.Count() - 1] == '\\' ? domainBase : domainBase + '\\';
        }

        public string[] GetOneArray(string[,] array)
        {
            string[] arr = new string[array.GetLength(1)];
            for (int i = 0; i < arr.Length; i++)
                arr[i] = array[i, 1];
            return arr;
        }

        /// <summary>
        /// Если в настройках управляющие символы, то они преобразуются в char
        /// </summary>
        /// <param name="str">Строка для конвертации</param>
        /// <returns>Полученный символ</returns>
        public char ToChar(string str)
        {
            if (str[0] == '\\')
            {
                switch (str.Last())
                {
                    case 't': return '\t';
                    case 'r': return '\r';
                    case 'v': return '\v';
                    case 'n': return '\n';
                    case 'b': return '\b';
                }
            }
            return str[0];
        }

        /// <summary>
        /// Проверяется возможность сохранения профиля в базе данных
        /// </summary>
        /// <returns>True, если профиль может быть сохранен</returns>
        public bool AbilitySave(Profile profile, ObservableCollection<IDialogViewModel> dialogs)
        {
            var list = profile.Locuses.Where(n => n.Id == 0);
            if (list.Count() > 0)
            {
                MessageWrongLocus(profile, dialogs, list);
                return false;
            }

            var locuses = profile.Locuses.Where(n=>n.Allelies.Count() == 0);
            if (locuses.Count() > 0)
            {
                MessageEmptyLocuses(profile, dialogs, locuses);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Считывает из настроек и возвращает значение видимый/не видимый для переданного типа профиля
        /// </summary>
        /// <param name="profileType">Тип профиля (int)</param>
        /// <returns>Если в настройках данный тип указан как видимый - возвращает true, иначе - false</returns>
        public bool GetProfileTypeVisible(int profileType)
        {
            switch (profileType)
            {
                case ProfileType.ID_EXPERT: return Common.Settings.VisibleExpert; // Эксперт
                case ProfileType.ID_CONTROL: return Common.Settings.VisibleControl; // Контроль 
                case ProfileType.ID_PROFILE: return Common.Settings.VisibleProfile; // Профиль
                default: return false;
            }
        }

        /// <summary>
        /// Возвращает имя для mdi формы, в зависимости от типа отображаемого профиля
        /// </summary>
        public string TitleMdiForm(Profile profile)
        {
            // ID_FROM_FILE = 0;
            // ID_EXPERT = 1;
            // ID_CONTROL = 2;
            // ID_PROFILE = 3; // CREATED

            switch (profile.TypeId)
            {
                case ProfileType.ID_FROM_FILE:
                    return $"{profile.Name} (из файла)";
                case ProfileType.ID_EXPERT:
                    return $"{profile.Name} (контроль\\эксперт)";
                case ProfileType.ID_PROFILE:
                    return $"{profile.Name} (создан)";
                default:
                    return $"{profile.Name}";
            }
        }

        /// <summary>
        /// По переданному значение bool возвращает значение Visible
        /// </summary>
        /// <param name="flag">Флаг видимости или не видимоти</param>
        /// <returns>Visible, если flag true, Collapsed если false</returns>
        public Visibility BoolToCollapsed(bool flag)
        {
            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Возвращает булево значение перечисления Visibility
        /// </summary>
        /// <param name="visibility"></param>
        /// <returns></returns>
        public bool CollapsedToBool(Visibility visibility)
        {
            switch (visibility)
            {
                case Visibility.Visible:
                    return true;
                case Visibility.Hidden:
                case Visibility.Collapsed:
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Устанавливает позицию курсора для коллекции, используется при удалении. В функцию передается позиция выбранного элемента до удаления
        /// и на основе количества элеметнов в коллекции после удаления устанавливается позиция курсора
        /// </summary>
        /// <param name="index">Позиция курсора перед удалением</param>
        /// <param name="view">Коллекция</param>
        public void SetListPosition(int index, ICollectionView view)
        {
            if (view.IsEmpty)
                return;

            int count = view.Cast<object>().Count();

            if (index < count)
                view.MoveCurrentToPosition(index);
            else
                view.MoveCurrentToLast();
        }

        /// <summary>
        /// Возвращает идентификаторы типов видимых профилей
        /// </summary>
        /// <returns></returns>
        public IList<int> GetListVisibleProfile()
        {
            List<int> typeIds = new List<int>();
            if (Common.Settings.VisibleControl) typeIds.Add(ProfileType.ID_CONTROL);
            if (Common.Settings.VisibleExpert) typeIds.Add(ProfileType.ID_EXPERT);
            if (Common.Settings.VisibleProfile) typeIds.Add(ProfileType.ID_PROFILE);
            return typeIds;
        }

        /// <summary>
        /// Текстовые данные сохраняются в файле
        /// </summary>
        /// <param name="path">Путь к файлу для сохранения</param>
        /// <param name="contents"></param>
        public void SaveToFile(string path, string contents)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                if (!string.IsNullOrEmpty(contents))
                {
                    byte[] array = Encoding.Default.GetBytes(contents);
                    fs.Write(array, 0, array.Length);
                }
            }
        }

        public void MessageEmptyLocuses(Profile profile, ObservableCollection<IDialogViewModel> dialogs, IEnumerable<Locus> locuses)
        {
            StringBuilder sb = new StringBuilder($"{Common.Res.ExceptionExistsAlleleForLocus}\r\n");
            foreach (Locus item in locuses)
                sb.Append($"{Common.Res.MessageLocuses} {item.Name} {Common.Res.MessageAllelies} \r\n");
            new MessageBoxVM { Message = sb.ToString(), Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(dialogs);
        }

        public void MessageWrongLocus(Profile profile, ObservableCollection<IDialogViewModel> dialogs, IEnumerable<Locus> locuses)
        {
            StringBuilder sb = new StringBuilder($"{Common.Res.WrongLocusError} {profile.Name}\r\n");
            foreach (Locus item in locuses)
                sb.Append($"{Common.Res.MessageLocuses} {item.Name} {Common.Res.MessageAllelies} " +
                    $"{ item.Allelies.Where(n => n.Id == 0).Select(n => n.Name).Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + ", " + next)} " +
                    $"\r\n");
            new MessageBoxVM { Message = sb.ToString(), Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(dialogs);
        }

        public void MessageShow(string title, string message, MessageBoxImage image, ObservableCollection<IDialogViewModel> dialogs)
        {
            new MessageBoxVM { Message = message, Caption = title, Image = image }.Show(dialogs);
        }

        public ObservableCollection<IDialogViewModel> Dialogs(Window window)
        {
            if (window.DataContext is BaseDialog dc)
                return dc.Dialogs;
            return null;
        }
        public MainVM GetMainVM()
        {
            return (MainVM)Application.Current.MainWindow.DataContext;
        }

        public MainWindow GetMainWindow()
        {
            return Application.Current == null ? null : (MainWindow)Application.Current.MainWindow;
        }

        public bool MessageConfirm(bool confirm, string caption, string message, ObservableCollection<IDialogViewModel> dialogs)
        {
            return !confirm || new MessageBoxVM
            {
                Caption = caption,
                Message = message,
                Buttons = MessageBoxButton.YesNo,
                Image = MessageBoxImage.Question
            }
            .Show(dialogs) == MessageBoxResult.Yes;
        }

        public IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null)
                yield return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);

                if (child != null && child is T)
                    yield return (T)child;

                foreach (T childOfChild in FindVisualChildren<T>(child))
                    yield return childOfChild;
            }
        }

        public IEnumerable<Control> FindVisualChildren(Control depObj, string name)
        {
            if (depObj == null)
                yield return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {

                DependencyObject ctrl = VisualTreeHelper.GetChild(depObj, i);
                
                if (ctrl is Control child)
                {
                    if (child.Name == name)
                        yield return child;

                    foreach (Control childOfChild in FindVisualChildren(child, name))
                        yield return childOfChild;
                }
            }
        }

        public double GetLocusMutant(Locus locus)
        {
            IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == "LocusMenu");
            if (v == null)
                return 1;

            return v.PlugCallback.GetDouble(Tuple.Create("calc_avg", locus));
        }

        public object StartPluggin(string namePluggin)
        {
            IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == namePluggin);
            if (v == null)
                return 1;

            return v.PlugCallback.GetObject(Tuple.Create("show_plugin", string.Empty));
        }

        /// <summary>
        /// Задается ширина по умолчанию для столбцов таблицы расчетов ComputeTable
        /// </summary>
        public List<int> CalcWidth = new List<int>
        {
            100, 110, 105, 105, 105, 150, 210, 210, 110, 110
        };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="precision"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public string TruncateWithPrecision(double value, int precision)
        {
            if (precision < 0) throw new ArgumentOutOfRangeException(nameof(precision));

            string prepared = string.Format($"{{0:f{precision + 1}}}", value);
            return prepared.Substring(0, prepared.Length - (precision == 0 ? 2 : 1));
        }

    }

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

    public static class LINQExtension
    {
        
        public static T ElementAtOrDefaultChar<T>(this IEnumerable<T> list, int index, T @default)
        {
            return index >= 0 && index < list.Count() ? list.ElementAt(index) : @default;
        }

        public static IEnumerable<Profile> ProfileOrder<T>(this IEnumerable<T> source)
        {
            return ((IEnumerable<Profile>)source).OrderBy(n => n.Name, new ProfileComparerForOrder());
        }

        public static IEnumerable<Locus> LocusOrderEx<T>(this IEnumerable<T> source)
        {
            return ((IEnumerable<Locus>)source).OrderByDescending(n => n.AllowCalc).ThenBy(n => n.Ord).ThenBy(n => n.Name);
        }

        public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key,  TValue defaultValue)
        {
            return dictionary.TryGetValue(key, out TValue value) ? value : defaultValue;
        }
    }

    public class SystemAlphaNumberComparer : System.Collections.IComparer
    {
        public int Compare(object x_in, object y_in)
        {
            if (x_in is string x && y_in is string y)
            {
                return new ProfileComparerForOrder().Compare(x, y);
            }
            return 1;
        }
    }


}
