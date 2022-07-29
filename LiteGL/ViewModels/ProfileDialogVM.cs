using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using Cursors = System.Windows.Input.Cursors;

namespace LiteGL.ViewModels
{
    public class ProfileDialogVM : BaseVM
    {
        #region Constructor

        public ProfileDialogVM(Profile profile = null, PROFILE_TYPE_WINDOW typeWindow = PROFILE_TYPE_WINDOW.expert, bool withHandleAddAllele = false)
        {
            _TypeWindow = typeWindow;
            WithHandleAddAllele = withHandleAddAllele;

            Locuses = new ListCollectionView(Fb.Locus.Load().Select(n => new CheckedLocus(n)).ToList());
            Locuses.SortDescriptions.Add(new SortDescription("AllowCalc", ListSortDirection.Descending));
            Locuses.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));

            if (profile != null)
            {
                _Profile = new Profile(profile);

                FillProfileDialog();
            }
            else
                SelectedProfileType = ProfileTypes[0];

            ProfileLocuses = new ListCollectionView(_Profile.Locuses);
            ProfileLocuses.SortDescriptions.Add(new SortDescription("AllowCalc", ListSortDirection.Descending));
            ProfileLocuses.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));
        }

        private void FillProfileDialog()
        {
            Name = _Profile.Name;
            var collection = ProfileTypes.Where(n => n.Id == _Profile.TypeId);
            if (collection.Count() > 0)
                SelectedProfileType = collection.First();

            // Устанавливаются локусы
            foreach (Locus locus in _Profile.Locuses)
            {
                var items = Locuses.Cast<CheckedLocus>().Where(n => n.Id == locus.Id);
                if (items.Count() > 0)
                    items.First().IsChecked = true;
            }
        }

        #endregion

        #region Properties

        public ICollectionView ProfileLocuses { get; private set; }
        private Locus _CurrentProfileLocus => (Locus)ProfileLocuses.CurrentItem;

        public ICollectionView Locuses { get; private set; }
        private CheckedLocus _CurrentLocus => (CheckedLocus)Locuses.CurrentItem;

        private Profile _Profile = new Profile();
        public Profile Profile { get => _Profile; set { _Profile = value; OnPropertyChanged("Profile"); } }

        /// <summary>
        /// Возвращает или задает видимость типа профиля
        /// </summary>
        private Visibility _TypeVisibility = Visibility.Visible;
        public Visibility TypeVisibility { get => _TypeVisibility; set { _TypeVisibility = value; OnPropertyChanged("TypeVisibility"); } }

        private PROFILE_TYPE_WINDOW _TypeWindow;
        public PROFILE_TYPE_WINDOW TypeWindow { get => _TypeWindow; set { _TypeWindow = value; OnPropertyChanged("TypeWindow"); } }



        /// <summary>
        /// Определяет, будет ли форма иметь возможность ручного ввода аллели
        /// </summary>
        private bool _WithHandleAddAllele;
        public bool WithHandleAddAllele { get => _WithHandleAddAllele; set { _WithHandleAddAllele = value; OnPropertyChanged("WithHandleAddAllele"); } }

        /// <summary>
        /// Имя профиля
        /// </summary>
        private string _Name = String.Empty;
        public string Name
        {
            get => _Name;
            set
            {
                if (_Name == value)
                    return;
                _Name = value;
                IsEnabled = AllowSave();
                OnPropertyChanged("Name");
            }
        }
        public List<ProfileType> ProfileTypes { get; } = Fb.Profile.LoadProfilesType();

        /// <summary>
        /// Выбранный тип профиля
        /// </summary>
        private ProfileType _SelectedProfileType;
        public ProfileType SelectedProfileType
        {
            get => _SelectedProfileType;
            set
            {
                if (_SelectedProfileType == value)
                    return;

                _SelectedProfileType = value;
                IsEnabled = AllowSave();
                OnPropertyChanged("SelectedProfileType");
            }
        }

        /// <summary>
        /// Устанавливает видимость кнопки Ok
        /// </summary>
        private bool _IsEnabled;
        public bool IsEnabled { get => _IsEnabled; set { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } }

        private bool AllowSave()
        {
            if (_TypeWindow == PROFILE_TYPE_WINDOW.expert)
            {
                return !String.IsNullOrEmpty(Name)
                    && Locuses.Cast<CheckedLocus>().Where(n => n.IsChecked == true).Count() > 0
                    && SelectedProfileType != null;
            }
            else
                return !String.IsNullOrEmpty(Name)
                    && Locuses.Cast<CheckedLocus>().Where(n => n.IsChecked == true).Count() > 0;
        }

        #endregion

        #region Command

        /// <summary>
        /// Вызывает форму выбора нового аллеля, для добавления в локус
        /// </summary>
        private AllwaysExecCommand addAlleleCommand;
        public AllwaysExecCommand AddAlleleCommand => addAlleleCommand ?? (addAlleleCommand = new AllwaysExecCommand(
            obj =>
            {
                Locus locus = _CurrentProfileLocus;
                InnterAddAlllele(locus);

            }, obj => _CurrentProfileLocus == null ? false : _CurrentProfileLocus.Id != 0));
        private void InnterAddAlllele(Locus locus)
        {
            this.Dialogs.Add(new SelectAlleleDialogVM(locus, _WithHandleAddAllele)
            {
                Caption = Common.Res.SelectAlleleDialog_Title,

                OnOk = (sender) =>
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    try
                    {
                        SelectAlleleDialogVM sadlg = sender as SelectAlleleDialogVM;
                        locus.Allelies.Clear();
                        locus.Allelies = new ObservableCollection<Allele>(sadlg.Allelies.Where(n => n.IsChecked == true)
                            .Select(n => new Allele
                            {
                                Id = n.Id,
                                Name = n.Name,
                                Freq = n.Freq,
                                Unknown = n.Unknown,
                                LocusId = n.LocusId
                            }));

                        IsEnabled = AllowSave();

                        sender.Close();
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                },

                OnCancel = (sender) =>
                {
                    sender.Close();
                }
            });
        }

        /// <summary>
        /// Очищается список аллелей локуса
        /// </summary>
        private AllwaysExecCommand _DeleteAlleleCommand;
        public AllwaysExecCommand DeleteAlleleCommand => _DeleteAlleleCommand ?? (_DeleteAlleleCommand = new AllwaysExecCommand(
            obj =>
            {
                Locus locus = _CurrentProfileLocus;

                if (Common.Settings.EnableConfirmLocusDelete)
                {
                    if (new MessageBoxVM
                    {
                        Caption = Common.Res.LocusWindow_LocusDelete,
                        Message = string.Format(Common.Res.MessageDeleteAlleleFromLocus, locus.Name),
                        Buttons = MessageBoxButton.YesNo,
                        Image = MessageBoxImage.Question
                    }
                        .Show(this.Dialogs) == MessageBoxResult.Yes)
                        locus.Allelies.Clear();
                }
                else
                    locus.Allelies.Clear();

                IsEnabled = AllowSave();

            }, obj => _CurrentProfileLocus == null ? false : _CurrentProfileLocus.Id != 0 && _CurrentProfileLocus.Allelies.Count() > 0));

        /// <summary>
        /// Выбор или снятие выбора локуса
        /// </summary>
        private AllwaysExecCommand _SelectLocusCommand;
        public AllwaysExecCommand SelectLocusCommand => _SelectLocusCommand ?? (_SelectLocusCommand = new AllwaysExecCommand(
            obj =>
            {
                CheckedLocus locus = obj as CheckedLocus;
                if (locus.IsChecked)
                {
                    Profile.Locuses.Add(new Locus(locus, false));
                    IsEnabled = AllowSave();
                }
                else
                    deleteLocus(Profile.Locuses.Where(n => n.Id == locus.Id).First()); 

            }));

        /// <summary>
        /// Удаляется локус не существующий в базе данных
        /// </summary>
        private AllwaysExecCommand _DeleteUnexistLocus;
        public AllwaysExecCommand DeleteUnexistLocus => _DeleteUnexistLocus ?? (_DeleteUnexistLocus = new AllwaysExecCommand(
            obj =>
            {
                if (obj is Locus l)
                    deleteLocus(l);
            }));

        /// <summary>
        /// Возникает при двойном клике на выбранном checklocus, локус выбирается в список выбранных (если не выбран)
        /// и открывется форма выбора аллелей локуса
        /// </summary>
        private AllwaysExecCommand _DoubleAddAlleleCommand;
        public AllwaysExecCommand DoubleAddAlleleCommand => _DoubleAddAlleleCommand ?? (_DoubleAddAlleleCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is CheckedLocus locus)
                {
                    if (!locus.IsChecked)
                        locus.IsChecked = true;

                    ProfileLocuses.MoveCurrentTo(Profile.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault());
                    InnterAddAlllele(_CurrentProfileLocus);
                }
            }));

        /// <summary>
        /// Получение справки о форме экспертов/контролей
        /// </summary>
        private AllwaysExecCommand helpCommand;
        public AllwaysExecCommand HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.ProfileWork);
            }));

        #endregion

        private void deleteLocus(Locus locus)
        {
            Profile.Locuses.Remove(locus);
            IsEnabled = AllowSave();
        }

    }

    public enum PROFILE_TYPE_WINDOW { expert, fromFile, handle }
}
