using LiteGL.CommonSet;
using LiteGL.Converters;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace LiteGL.Compute
{
    /// <summary>
    /// Интерфейс итоговой таблицы расчета
    /// </summary>
    public class ComputeTable : BaseNotify
    {

        public ComputeTable(IComputeMethod computeMethod)
        {
            ComputeMethod = computeMethod;

            IsVisible = new IsVisible(computeMethod);

            ComputeTableChanaged();
        }

        #region Properties

        /// <summary>
        /// Возвращает видимость профиля при обращении к нему через индексатор 
        /// </summary>
        public IsVisible IsVisible { get; private set; }

        public IsEnabled IsEnabled { get; private set; }

        /// <summary>
        /// Возвращает видимость опций расчета, при обращении к ним через индексатор
        /// Options[0]: P – вероятность случайного совпадения
        /// Options[1]: LR – отношение правдоподобия
        /// Options[2]: PP – вероятность идентичности /родства
        /// </summary>
        public HasOption HasOption { get; private set; }
        public VisibleOptions VisibleOptions { get; private set; }

        /// <summary>
        /// Если вычисляется смесь - true, иначе - false
        /// </summary>
        public bool IsBlend => ComputeMethod.IsBlend;

        private string _Reason;
        /// <summary>
        /// A message string containing information about the reasons for not performing the calculation
        /// </summary>
        public string Reason
        {
            get => _Reason;
            set
            {
                _Reason = value;
                if (value != string.Empty)
                    Clear();

                OnPropertyChanged("Reason");
            }
        }

        private IComputeMethod _ComputeMethod;
        /// <summary>
        /// Применяемый метод расчета
        /// </summary>
        public IComputeMethod ComputeMethod
        {
            get => _ComputeMethod;
            set
            {
                _ComputeMethod = value;
                IsVisible = new IsVisible(value); OnPropertyChanged("IsVisible");
                IsEnabled = new IsEnabled(value); OnPropertyChanged("IsEnabled");
                HasOption = new HasOption(value); OnPropertyChanged("HasOption");
                VisibleOptions = new VisibleOptions(value); OnPropertyChanged("VisibleOptions");
            }
        }

        /// <summary>
        /// Строки таблицы
        /// </summary>
        public ObservableCollection<ComputeRows> Items { get; set; } = new ObservableCollection<ComputeRows>();

        /// <summary>
        /// Добавление локусов в итоговую таблицу расчета
        /// <param name="rd">Локус расчета прямой гипотезы</param>
        /// <param name="rr">Локус расчета обратной гипотезы</param>
        /// </summary>
        public void Add(ComputeRows rows)
        {
            rows.Index = Items.Count();
            Items.Add(rows);
            if (rows.Direct == null)
                return;

            Diff = rows.Direct.IsMutant ? Diff++ : Diff;
            Direct = Direct == 0 ? rows.Direct.ResultFormula.Result : Direct * rows.Direct.ResultFormula.Result;
            if (rows.Reverse != null)
                Reverse = Reverse == 0 ? rows.Reverse.ResultFormula.Result : Reverse * rows.Reverse.ResultFormula.Result;
        }

        /// <summary>
        /// Количество локусов, в которых не совпадают аллели
        /// </summary>
        public int Diff { get; set; } = 0;

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double Direct { get; set; } = 0;

        /// <summary>
        /// 1 / Direct
        /// </summary>
        public double InvertDirect => 1 / Direct;

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        public double Reverse { get; set; }

        /// <summary>
        /// 1 / Reverse
        /// </summary>
        public double InvertReverse => 1 / Reverse;

        /// <summary>
        /// Отношение вероятностей 
        /// Direct / Reverse
        /// </summary>
        public double LR => Direct / Reverse;

        #endregion

        #region Methods

        public bool SetProfiles(int idx, Profile cp)
        {

            if (ComputeMethod == null)
            {
                Reason = Common.Res.BlendWindow_Reason8;
                return false;
            }

            ComputeMethod.Profiles[idx].Profile = cp;

            return CheckReason();
        }

        public bool SetMethod(IComputeMethod cm, LinkList<Profile> profiles)
        {
            ComputeMethod = cm;
            for (int i = 0; i < ComputeMethod.Count; i++)
                ComputeMethod.Profiles[i].Profile = profiles.Currents[i];

            ComputeTableChanaged();
            return CheckReason();
        }

        private void ComputeTableChanaged()
        {
            OnPropertyChanged("ComputeMethod");
            OnPropertyChanged("IsBlend");
            OnPropertyChanged("IsLR");
            OnPropertyChanged("IsP");
            OnPropertyChanged("IsPP");
        }

        public void Clear()
        {
            Items.Clear();
            Direct = 0;
            Reverse = 0;
            Diff = 0;
        }

        #endregion

        #region Helper

        private bool CheckReason()
        {
            Reason = string.Empty;

            // Метод должен быть выбран
            if (ComputeMethod == null)
                Reason = Common.Res.BlendWindow_Reason8;

            // Все профили должны быть заполнены
            for (int i = 0; i < ComputeMethod.Profiles.Where(n=>!n.IsUnknown).Count(); i++)
                if (ComputeMethod.Profiles[i].Profile == null)
                {
                    Reason = Common.Res.BlendWindow_Reason2;
                    break;
                }

            return Reason == string.Empty;
        }

        #endregion


    }

    public class IsVisible
    {
        private IComputeMethod _ComputeMethod;

        public IsVisible(IComputeMethod cm)
        {
            _ComputeMethod = cm;
        }

        public Visibility this[int idx]
        {
            get
            {
                return idx < _ComputeMethod.Count ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }

    public class IsEnabled
    {
        private IComputeMethod _ComputeMethod;

        public IsEnabled(IComputeMethod cm)
        {
            _ComputeMethod = cm;
        }

        public bool this[int idx]
        {
            get
            {
                if (idx >= _ComputeMethod.Count)
                    return false;

                return _ComputeMethod.Profiles[idx].Caption != PluggersRes.blend_unknown_person;
            }
        }
    }

    public class HasOption
    {
        private IComputeMethod _ComputeMethod;
        public HasOption(IComputeMethod cm)
        {
            _ComputeMethod = cm;
        }

        public bool this[int idx]
        {
            get
            {
                return idx <= _ComputeMethod.Options.Count - 1;
            }
        }
    }

    public class VisibleOptions
    {
        private IComputeMethod _ComputeMethod;
        public VisibleOptions(IComputeMethod cm)
        {
            _ComputeMethod = cm;
        }

        public Visibility this[int idx]
        {
            get
            {
                return new HasOption(_ComputeMethod)[idx] ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}
