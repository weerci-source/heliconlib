using HLibCore;
using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Observer;
using HLibCore.Ordinary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public ObservableCollection<Synonym> Synonyms { get; } = Synonym.Load();

        #endregion

        #region Commands

        /// <summary>
        /// Add new synonym
        /// </summary>
        private RelayCommand _AddSynonymCommand;
        public RelayCommand AddSynonymCommand => _AddSynonymCommand ?? (_AddSynonymCommand = new RelayCommand(
            obj =>
            {
                CreateDialog(new SynonymDialogVM()
                {
                    Caption = Res.synonym_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                        try
                        {
                            Synonym synonym = new Synonym()
                            {
                                Name = ((SynonymDialogVM)sender).Name,
                                Locus = ((SynonymDialogVM)sender).ViewLocuses.CurrentItem as Locus,
                            };

                            Synonym.InsertDb(synonym);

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
                                Common.UserMessage.Send(Res.message_synonym_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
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
        private RelayCommand _EditSynonymCommand;
        public RelayCommand EditSynonymCommand => _EditSynonymCommand ?? (_EditSynonymCommand = new RelayCommand(
            obj =>
            {
                if (obj is Synonym synonym)
                {
                    CreateDialog(new SynonymDialogVM(synonym)
                    {
                        Caption = Res.synonym_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {

                                // copying the object in case the method UpdateDb throws an exception
                                Synonym copySynonym = synonym.ShallowCopy;

                                copySynonym.Name = ((SynonymDialogVM)sender).Name;
                                copySynonym.Locus = ((SynonymDialogVM)sender).ViewLocuses.CurrentItem as Locus;

                                Synonym.UpdateDb(copySynonym);

                                synonym.Name = copySynonym.Name;
                                synonym.Locus = copySynonym.Locus;

                                // Update view
                                ViewSynonym.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditSynonymCommand" };

                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    Common.UserMessage.Send(Res.message_synonym_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                                }
                                else
                                    Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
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
        private RelayCommand _DeleteSynonymCommand;
        public RelayCommand DeleteSynonymCommand => _DeleteSynonymCommand ?? (_DeleteSynonymCommand = new RelayCommand(
            obj =>
            {
                if (!Routine.Confirm(Res.confirm_synonym_delete, Settings.Get.ConfirmSynonymDelete))
                    return;

                IList<Synonym> synonyms = (obj as IList<Object>).Cast<Synonym>().ToList();

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    Synonym.DeleteDb(synonyms.ToList());

                    // Update view
                    foreach (Synonym item in synonyms.ToList())
                        ViewSynonym.Remove(item);
                    InteractionMsg = new InteractionMsg { Name = "DeleteSynonymCommand" };

                }
                catch (Exception ex)
                {
                    Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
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
