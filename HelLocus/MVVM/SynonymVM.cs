using LIteGL.Core.MVVM;
using LIteGL.Core.Observer;
using LIteGL.Core.Ordinary;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace HelLocus.MVVM
{
    public class SynonymVM : BaseVM
    {
        private Locus _Locus;
        public SynonymVM(Locus locus) : base(true)
        {
            _Locus = locus;
            ViewSynonym = new CollectionViewSource { Source = Synonyms }.View as ListCollectionView;
            ViewSynonym.CustomSort = new SortSynonymView();
        }

        #region Properties

        public ListCollectionView ViewSynonym { get; set; }

        public ObservableCollection<Synonym> Synonyms { get; } = new ObservableCollection<Synonym>(Fb.Locus.LoadSynonym());

        #endregion

        #region Commands

        /// <summary>
        /// Add new synonym
        /// </summary>
        private AllwaysExecCommand<object> _AddSynonymCommand;
        public AllwaysExecCommand<object> AddSynonymCommand => _AddSynonymCommand ?? (_AddSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                CreateDialog(new SynonymDialogVM()
                {
                    Caption = PluggersRes.synonym_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                        try
                        {
                            string currentName = ((SynonymDialogVM)sender).Name;
                            Locus currentLocus = ((SynonymDialogVM)sender).ViewLocuses.CurrentItem as Locus;

                            Synonym synonym = LocusHandler.Item.AddSynonym(currentLocus, currentName);

                            // Update view
                            ViewSynonym.AddNewItem(synonym);
                            ViewSynonym.CommitNew();
                            ViewSynonym.MoveCurrentTo(synonym);
                            InteractionMsg = new InteractionMsg { Name = "AddSynonymCommand" };

                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_synonym_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }

                    },
                    OnCancel = (sender) =>
                    {
                        this.Close();
                    }
                });
            }));

        /// <summary>
        /// Edit synonym
        /// </summary>
        private AllwaysExecCommand<object> _EditSynonymCommand;
        public AllwaysExecCommand<object> EditSynonymCommand => _EditSynonymCommand ?? (_EditSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is Synonym synonym)
                {
                    CreateDialog(new SynonymDialogVM(synonym)
                    {
                        Caption = PluggersRes.synonym_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {

                                // copying the object in case the method UpdateDb throws an exception
                                Synonym copySynonym = synonym.ShallowCopy;
                                Locus currentLocus = ((SynonymDialogVM)sender).ViewLocuses.CurrentItem as Locus;

                                copySynonym.LocusName = currentLocus.Name;
                                copySynonym.Name = ((SynonymDialogVM)sender).Name;
                                copySynonym.LocusId = currentLocus.Id;

                                LocusHandler.Item.EditSynonym(copySynonym);

                                synonym.LocusName = copySynonym.LocusName;
                                synonym.Name = copySynonym.Name;
                                synonym.LocusId = copySynonym.LocusId;

                                // Update view
                                ViewSynonym.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditSynonymCommand" };

                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_synonym_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                                }
                                else
                                    LIteGL.Core.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }
                        },
                        OnCancel = (sender) =>
                        {
                            this.Close();
                        }
                    });
                }
            }, obj => ViewSynonym.Count > 0));

        /// <summary>
        /// Delete synonym
        /// </summary>
        private AllwaysExecCommand<object> _DeleteSynonymCommand;
        public AllwaysExecCommand<object> DeleteSynonymCommand => _DeleteSynonymCommand ?? (_DeleteSynonymCommand = new AllwaysExecCommand(
            obj =>
            {
                if (!Routine.Confirm(PluggersRes.confirm_synonym_delete, Common.Settings.EnableConfirmSynonymDelete))
                    return;

                IList<Synonym> synonyms = (obj as IList<Object>).Cast<Synonym>().ToList();

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    LocusHandler.Item.DeleteSynonym(synonyms.ToList());

                    // Update view
                    foreach (Synonym item in synonyms.ToList())
                        ViewSynonym.Remove(item);
                    InteractionMsg = new InteractionMsg { Name = "DeleteSynonymCommand" };

                }
                catch (Exception ex)
                {
                    LIteGL.Core.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, obj => ViewSynonym.Count > 0));

        #endregion

        #region Observer
        public override void OnNext(SysMessageInfo value)
        {
            base.OnNext(value);
        }
        #endregion
    }
}
