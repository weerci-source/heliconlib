using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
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
    public class SynonymVM : CustomDialogVM, IObserverLg<MessageInfo>
    {
        private readonly List<Synonym> _Synonyms = Fb.Locus.LoadSynonym();

        private readonly ICollectionView _SynonymView;
        public ICollectionView SynonymView => _SynonymView;

        public SynonymVM(bool isModal = true) : base(isModal)
        {
            _SynonymView = CollectionViewSource.GetDefaultView(_Synonyms);
            _SynonymView.SortDescriptions.Add(new SortDescription("AllowCalc", ListSortDirection.Descending));
            _SynonymView.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));

        }

        public bool IsEnabled { get; private set; }

        public Synonym CurrentSynonym => _SynonymView.CurrentItem as Synonym;
        
        #region Commands

        /// <summary>
        /// Команда создания нового профиля
        /// </summary>
        private AllwaysExecCommand _AddSynonymCommand;
        public AllwaysExecCommand AddSynonymCommand => _AddSynonymCommand ?? (_AddSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                new SynonymDialogVM()
                {
                    Caption = Common.Res.LocusWindow_Synonym,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is SynonymDialogVM sdvm)
                            {
                                Synonym s = LocusHandler.Item.AddSynonym(sdvm.CurrentLocus, sdvm.SynonymName);
                                _Synonyms.Add(s);
                                SynonymView.Refresh();
                                SynonymView.MoveCurrentTo(SynonymView.Cast<Synonym>().Where(n => n.Id == s.Id).FirstOrDefault());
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
                }.Show(this.Dialogs);
            }));

        /// <summary>
        /// Команда редактирования профиля
        /// </summary>
        private AllwaysExecCommand _EditSynonymCommand;
        public AllwaysExecCommand EditSynonymCommand => _EditSynonymCommand ?? (_EditSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                new SynonymDialogVM(new Synonym(CurrentSynonym))
                {
                    Caption = Common.Res.LocusWindow_Synonym,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is SynonymDialogVM sdvm)
                            {
                                CurrentSynonym.LocusName = sdvm.CurrentLocus.Name;
                                CurrentSynonym.Name = sdvm.SynonymName;
                                CurrentSynonym.LocusId = sdvm.CurrentLocus.Id;

                                LocusHandler.Item.EditSynonym(CurrentSynonym);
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
                }.Show(this.Dialogs);
            }, obj => CurrentSynonym != null));

        /// <summary>
        /// Команда удаления профиля
        /// </summary>
        private AllwaysExecCommand _DeleteSynonymCommand;
        public AllwaysExecCommand DeleteSynonymCommand => _DeleteSynonymCommand ?? (_DeleteSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                IList<Synonym> synonym = (obj as IList<Object>).Cast<Synonym>().ToList();
                int curPos = SynonymView.CurrentPosition;

                if (Common.Settings.EnableConfirmSynonymDelete)
                {
                    if (new MessageBoxVM
                    {
                        Caption = Common.Res.LocusWindow_SynonymDelete,
                        Message = synonym.Count > 1 ? String.Format(Common.Res.MessageDeleteSynonyms, synonym.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                        : String.Format(Common.Res.MessageDeleteSynonym, synonym[0].Name),
                        Buttons = MessageBoxButton.YesNo,
                        Image = MessageBoxImage.Question
                    }
                        .Show(this.Dialogs) == MessageBoxResult.Yes)
                        LocusHandler.Item.DeleteSynonym(synonym);
                }
                else
                    LocusHandler.Item.DeleteSynonym(synonym);

                Common.Routing.SetListPosition(curPos, SynonymView);

            }, obj => CurrentSynonym != null));

        private AllwaysExecCommand _HelpCommand;
        public AllwaysExecCommand HelpCommand => _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Synonym);
            }));

        #endregion

        #region Observer

        public void OnCompleted()
        {
            //throw new NotImplementedException();
        }
        public void OnError(Exception error)
        {
            //throw new NotImplementedException();
        }
        public void OnNext(MessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.DeleteSynonym:
                    deleteSynonym(value);
                    break;
                default:
                    break;
            }
        }

        private void deleteSynonym(MessageInfo value)
        {
            _Synonyms.Remove(_Synonyms.Where(n => n.Id == ((Synonym)value.obj).Id).First());
            SynonymView.Refresh();
        }

        #endregion

    }

}
