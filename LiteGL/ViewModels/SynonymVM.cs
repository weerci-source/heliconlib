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
using LIteGL.Core.Ordinary;

namespace LiteGL.ViewModels
{
    public class SynonymVM : BaseVM, IObserverLg<MessageInfo>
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
        private AllwaysExecCommand<object> _AddSynonymCommand;
        public AllwaysExecCommand<object> AddSynonymCommand => _AddSynonymCommand ?? (_AddSynonymCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new SynonymDialogVM()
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

                            sender.CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            }));

        /// <summary>
        /// Команда редактирования профиля
        /// </summary>
        private ActionCommand<object> _EditSynonymCommand;
        public ActionCommand<object> EditSynonymCommand => _EditSynonymCommand ?? (_EditSynonymCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new SynonymDialogVM(new Synonym(CurrentSynonym))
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

                            sender.CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            },
            obj => CurrentSynonym != null));

        /// <summary>
        /// Команда удаления профиля
        /// </summary>
        private ActionCommand<List<Synonym>> _DeleteSynonymCommand;
        public ActionCommand<List<Synonym>> DeleteSynonymCommand => _DeleteSynonymCommand ?? (_DeleteSynonymCommand = new ActionCommand<List<Synonym>>(this,
            synonym =>
            {
                int curPos = SynonymView.CurrentPosition;

                if (Routine.Confirm(
                    synonym.Count > 1 ? String.Format(Common.Res.MessageDeleteSynonyms, synonym.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                        : String.Format(Common.Res.MessageDeleteSynonym, synonym[0].Name),
                    Common.Settings.EnableConfirmSynonymDelete) == ConfirmResult.None)
                    return;
                else
                    LocusHandler.Item.DeleteSynonym(synonym);

                Common.Routing.SetListPosition(curPos, SynonymView);

            },
            obj => CurrentSynonym != null));

        private AllwaysExecCommand<object> _HelpCommand;
        public AllwaysExecCommand<object> HelpCommand => _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Synonym);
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
