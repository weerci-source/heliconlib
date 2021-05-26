using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using LiteGL.Research;
using MegaC.Reports;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Cursors = System.Windows.Input.Cursors;

namespace LiteGL.ViewModels
{
    public class FrameProfileVM : CustomDialogVM
    {
        public FrameProfileVM(Profile profile, ObservableCollection<IDialogViewModel> dialogs)
        {
            Dialogs = dialogs;
            Profile = profile;
        }

        public Profile Profile { get; set; }

        public bool IsExpertControl => Profile.TypeId == 1 || Profile.TypeId == 2;

        public string HeaderListAllelies => $"{Common.Res.ProfileWindow_Alleles}    " + Profile.Locuses.GroupBy(g => g.Allelies.Count()).OrderBy(n=>n.Key)
            .Select(g => $"{(g.Key == 0 ? "0" : Common.ToRoman(g.Key))}-{g.Count()}").Aggregate((n, next) => n + "; " + next);
        
        public string HeaderListLocuses => $"{Common.Res.MainWindow_Locuses}   {Profile.Locuses.Count()} ({Profile.Locuses.Where(n=>n.Allelies.Count() > 0).Count()})";

        #region Command

        /// <summary>
        /// Загрузка профилией из файла
        /// </summary>
        private RelayCommand _LoadProfileCommand;
        public RelayCommand LoadProfileCommand => _LoadProfileCommand ?? (_LoadProfileCommand = new RelayCommand(
            obj =>
            {
                var dlg = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = (Fb.Dictionary.LoadFileStruct().Aggregate("", (total, next) => total + "|" + next.FileDesc) + "|All files(*.*)|*.*").Remove(0, 1),
                    Multiselect = false
                };

                if (dlg.Show(this.Dialogs))
                {
                    this.Dialogs.Add(new ProfileFromFileVM(dlg.FileName)
                    {
                        Caption = Common.Res.ProfileFromFileWindow_Title,

                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Wait;
                            try
                            {
                                if (sender is ProfileFromFileVM pvm)
                                {
                                    // Выбираем уникальные локусы из выбранных профилей
                                    var collection = pvm.Profiles.Where(n => n.IsChecked);
                                    var locuses = collection.SelectMany(n => n.Locuses).Distinct(new LocusNameComparer());
                                    var emptyLocuses = Profile.Locuses.Where(n => n.Allelies.Count == 0).Except(locuses, new LocusNameComparer());

                                    Profile.Locuses = new ObservableCollection<Locus>(Profile.Locuses.Where(n => n.Allelies.Count > 0).
                                        Union(locuses, new LocusNameComparer()).Union(emptyLocuses, new LocusNameComparer()));
                                }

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
            }));

        /// <summary>
        /// Команда вызова прямой идентификации
        /// </summary>
        private RelayCommand directIdentCommand;
        public RelayCommand DirectIdentCommand => directIdentCommand ?? (directIdentCommand = new RelayCommand(
            obj =>
            {
                // Проверка двух аллелей
                if (Profile.Locuses.Any(n => n.Allelies.Count() > 2))
                {
                    new MessageBoxVM
                    {
                        Caption = Common.Res.MainWindow_Title,
                        Message = Common.Res.DirectIdentity_Message,
                        Buttons = MessageBoxButton.OK,
                        Image = MessageBoxImage.Warning
                    }.Show(this.Dialogs);
                    return;
                }

                if (Profile.Locuses.SelectMany(n => n.Allelies).Count() == 0)
                {
                    new MessageBoxVM
                    {
                        Caption = Common.Res.MainWindow_Title,
                        Message = Common.Res.ExceptionExistsAlleleForLocus,
                        Buttons = MessageBoxButton.OK,
                        Image = MessageBoxImage.Warning
                    }.Show(this.Dialogs);
                    return;
                }

                CognationPresenter.Build(Profile);
                new ReportTemplates().RecognationToExcel(CognationPresenter.Presenter, CognationPresenter.Method);
            }
          ));

        /// <summary>
        /// Команда выгрузки прямого отчета в Word
        /// </summary>
        private RelayCommand _DirectIdentToWordCommand;
        public RelayCommand DirectIdentToWordCommand => _DirectIdentToWordCommand ?? (_DirectIdentToWordCommand = new RelayCommand(
            obj =>
            {
                // Проверка двух аллелей
                if (Profile.Locuses.Any(n => n.Allelies.Count() > 2))
                {
                    new MessageBoxVM
                    {
                        Caption = Common.Res.MainWindow_Title,
                        Message = Common.Res.DirectIdentity_Message,
                        Buttons = MessageBoxButton.OK,
                        Image = MessageBoxImage.Warning
                    }.Show(this.Dialogs);
                    return;
                }
                if (Profile.Locuses.SelectMany(n => n.Allelies).Count() == 0)
                {
                    new MessageBoxVM
                    {
                        Caption = Common.Res.MainWindow_Title,
                        Message = Common.Res.ExceptionExistsAlleleForLocus,
                        Buttons = MessageBoxButton.OK,
                        Image = MessageBoxImage.Warning
                    }.Show(this.Dialogs);
                    return;
                }

                CognationPresenter.Build(Profile);
                new ReportTemplates().DirectIdentityToWord(CognationPresenter.Presenter);
            }));

        /// <summary>
        /// Редактирование профиля
        /// </summary>
        private RelayCommand _EditProfileCommand;
        public RelayCommand EditProfileCommand => _EditProfileCommand ?? (_EditProfileCommand = new RelayCommand(
            obj =>
            {
                if (IsExpertControl)
                    return;

                this.Dialogs.Add(new ProfileDialogVM(Profile, PROFILE_TYPE_WINDOW.fromFile, true)
                {
                    Caption = Common.Res.ProfileWindow_EditProfile,
                    IsEnabled = false,
                    TypeVisibility = Visibility.Hidden,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            ProfileDialogVM pd = sender as ProfileDialogVM;

                            Profile.Name = pd.Name;
                            Profile.Locuses = pd.Profile.Locuses;

                            ProfileHandler.Item.EditProfileFromFile(Profile);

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
            }));

        private RelayCommand _CopyProfileCommand;
        public RelayCommand CopyProfileCommand => _CopyProfileCommand ?? (_CopyProfileCommand = new RelayCommand(
            obj =>
            {
                /*
                 Sidorov: CSF1PO - 10, 13; D3S1358 - 15.1, 17; D5S818 - 10,10; D7S820 - 7.3, 7.3; ... и т.д.
                 */
                
                bool isClearProfile = Profile.Locuses.Where(n => n.Allelies.Count() > 2).Count() == 0;

                StringBuilder sb = new StringBuilder(Profile.Name + ": ");
                foreach (var item in Profile.Locuses.OrderBy(n => n.Name).OrderBy(n => n.Ord).OrderByDescending(n => n.AllowCalc))
                {
                    if (item.Allelies.Count == 0)
                        continue;

                    sb.Append(item.Name + " - ");
                    // Дублируем гомозиготную аллель для чистого локуса
                    if (isClearProfile && item.Allelies.Count == 1)
                    {
                        string alleleName = item.Allelies.Select(n => n.Name).FirstOrDefault();
                        sb.Append($"{alleleName}, {alleleName}");
                    }
                    else
                        sb.Append(item.Allelies.OrderBy(n=>n.Ord).Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"));
                    sb.Append("; ");
                }
                sb.Length -= 2;

                // Пытаеся добавить в Clipboard
                var myEncoding = Encoding.Default;
                var abyDataStr = myEncoding.GetBytes(sb.ToString());
                Clipboard.SetDataObject(myEncoding.GetString(abyDataStr));
                
                new MessageBoxVM { Message = string.Format(Common.Res.ProfileWindow_ProfileCopied, sb.ToString()), Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Information }.Show(Dialogs);
            }));

        /// <summary>
        /// Вызов справки
        /// </summary>
        private RelayCommand _HelpCommand;
        public RelayCommand HelpCommand => _HelpCommand ?? (_HelpCommand = new RelayCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.ProfileWork);
            }));

        #endregion

        #region Observer

        /// <summary>
        /// Управление передается из родительского контейнера, именно он реализует интерфейс IObservable
        /// </summary>
        /// <param name="value"></param>
        public void OnNext(MessageInfo value)
        {
            OnPropertyChanged("HeaderListAllelies");
            OnPropertyChanged("HeaderListLocuses");
            switch (value.MessageType)
            {

                default:
                    break;
            }
        }

        #endregion
    }
}
