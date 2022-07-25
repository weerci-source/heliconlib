using HelLocus.MVVM;
using LIteGL.Core.MVVM;
using LIteGL.Core.Observer;
using LIteGL.Core.Ordinary;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using MegaC.Reports;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace HelLocus
{
    public class HelLocusVM : BaseVM
    {
        public HelLocusVM(bool isObserver = true) : base(isObserver)
        {
            ViewLocuses = new CollectionViewSource { Source = Locuses }.View as ListCollectionView;
            ViewLocuses.CustomSort = new SortLocusesView();
            ViewLocuses.CurrentChanged += ViewLocuses_CurrentChanged1;
            ViewAllelies = new CollectionViewSource { Source = Locuses.SelectMany(n => n.Allelies).ToList() }.View as ListCollectionView;
            ViewAllelies.CustomSort = new SortAlleleView();
            ViewAllelies.Filter = IsLocusAlleles;
        }

        private bool IsLocusAlleles(object obj)
        {
            if (ViewLocuses.Count == 0 || ViewLocuses.CurrentItem == null)
                return false;
            return ((Allele)obj).LocusId == ((Locus)ViewLocuses.CurrentItem).Id;
        }
        private void ViewLocuses_CurrentChanged1(object sender, EventArgs e)
        {
            ViewAllelies.Filter = IsLocusAlleles;
            ViewAllelies.MoveCurrentToFirst();
        }

        #region Properties

        public ListCollectionView ViewLocuses { get; set; }
        public ListCollectionView ViewAllelies { get; set; }
        public ObservableCollection<Locus> Locuses { get; } = new ObservableCollection<Locus>(Fb.Locus.Load());

        #endregion

        #region Commands

        /// <summary>
        /// The locus moves up the list by one position. If CommandParametr > 0 - move down, else - move up
        /// </summary>
        private RelayCommand _MoveUpLocusCommand;
        public RelayCommand MoveUpLocusCommand => _MoveUpLocusCommand ?? (_MoveUpLocusCommand = new RelayCommand(
            obj =>
            {
                MoveLocus(-1);
                InteractionMsg = new InteractionMsg { Name = "MoveUpLocusCommand" };
            }, obj => ViewLocuses.CurrentPosition > 0));

        /// <summary>
        /// The locus moves down the list by one position. If CommandParametr > 0 - move down, else - move up
        /// </summary>
        private RelayCommand _MoveDownLocusCommand;
        public RelayCommand MoveDownLocusCommand => _MoveDownLocusCommand ?? (_MoveDownLocusCommand = new RelayCommand(
            obj =>
            {
                MoveLocus(1);
                InteractionMsg = new InteractionMsg { Name = "MoveDownLocusCommand" };
            }, obj => ViewLocuses.Count > 0 && ViewLocuses.CurrentPosition < ViewLocuses.Count - 1));

        private void MoveLocus(object obj)
        {
            if (obj is int i)
            {
                if (ViewLocuses.CurrentPosition == 0 && i < 0)
                    return;

                if (ViewLocuses.CurrentPosition == ViewLocuses.Count - 1 && i > 0)
                    return;

                Locus fromItem = ((Locus)ViewLocuses.CurrentItem);
                int idx = fromItem.Ord;

                Locus toItem = ((Locus)ViewLocuses.GetItemAt(ViewLocuses.CurrentPosition + (i > 0 ? 1 : -1)));
                LocusHandler.Item.Move(fromItem, toItem);

                ViewLocuses.EditItem(fromItem);
                fromItem.Ord = toItem.Ord;
                toItem.Ord = idx;
                ViewLocuses.CommitEdit();

                InteractionMsg = new InteractionMsg { Name = "MoveLocusCommand" };
            }
        }

        /// <summary>
        /// Add new locus
        /// </summary>
        private RelayCommand _AddLocusCommand;
        public RelayCommand AddLocusCommand => _AddLocusCommand ?? (_AddLocusCommand = new RelayCommand(
            obj =>
            {
                CreateDialog(new EditLocusDialogVM
                {
                    Caption = LiteGL.CommonSet.PluggersRes.locus_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            EditLocusDialogVM editLocusForm = (EditLocusDialogVM)sender;

                            Locus locus = new Locus()
                            {
                                Name = editLocusForm.LocusName,
                                AllowCalc = editLocusForm.AllowCalculate,
                                MinFreq = Convert.ToDouble(editLocusForm.MinFreq.Replace('.', ',')),
                                Population = editLocusForm.ViewPopulations.CurrentItem as Population,
                                //Mutant = Convert.ToDouble(((EditLocusDialogVM)sender).Mutant.Replace('.', ','))
                            };
#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                            LocusHandler.Item.Add(locus);

                            if(editLocusForm.Mutant != string.Empty)
                                Fb.Locus.UpdateMutation(locus, Convert.ToDouble(editLocusForm.Mutant.Replace('.', ',')));
                            else
                                Fb.Locus.MutationClear(locus.Id);

                            SysMessage.Get.Start(new SysMessageInfo
                            {
                                MessageType = LIteGL.Core.Observer.MessageType.AddLocus,
                                obj = locus,
                            });

                            // Update view
                            Locuses.Add(locus);
                            ViewLocuses.MoveCurrentTo(locus);
                            InteractionMsg = new InteractionMsg { Name = "AddLocusCommand" };
#endif

                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
        /// Edit locus
        /// </summary>
        private RelayCommand _EditLocusCommand;
        public RelayCommand EditLocusCommand => _EditLocusCommand ?? (_EditLocusCommand = new RelayCommand(
            obj =>
            {
                if (obj is Locus locus)
                {
                    CreateDialog(new EditLocusDialogVM(locus)
                    {
                        Caption = PluggersRes.locus_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {
                                // copying the object in case the method UpdateDb throws an exception
                                Locus copyLocus = locus.ShallowCopy;
                                EditLocusDialogVM editLocusForm = (EditLocusDialogVM)sender;

#if TRIAL
                                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                                copyLocus.Name = editLocusForm.LocusName;
                                copyLocus.AllowCalc = editLocusForm.AllowCalculate;
                                copyLocus.MinFreq = Convert.ToDouble(editLocusForm.MinFreq.Replace('.', ','));
                                copyLocus.Population = editLocusForm.ViewPopulations.CurrentItem as Population;

                                LocusHandler.Item.Edit(copyLocus);

                                if (editLocusForm.Mutant == string.Empty)
                                {
                                    Fb.Locus.MutationClear(locus.Id);
                                    SysMessage.Get.Start(new SysMessageInfo
                                    {
                                        MessageType = LIteGL.Core.Observer.MessageType.ClearMutation,
                                        obj = locus,
                                    });
                                }
                                else
                                    Fb.Locus.UpdateMutation(locus, Convert.ToDouble(((EditLocusDialogVM)sender).Mutant.Replace('.', ',')));

                                SysMessage.Get.Start(new SysMessageInfo
                                {
                                    MessageType = LIteGL.Core.Observer.MessageType.EditLocus,
                                    obj = copyLocus,
                                });

#endif

                                locus.Name = copyLocus.Name;
                                locus.AllowCalc = copyLocus.AllowCalc;
                                locus.MinFreq = copyLocus.MinFreq;
                                locus.Population = copyLocus.Population;

                                // Update view
                                ViewLocuses.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditLocusCommand" };

                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
            }, obj => ViewLocuses.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private RelayCommand _DeleteLocusCommand;
        public RelayCommand DeleteLocusCommand => _DeleteLocusCommand ?? (_DeleteLocusCommand = new RelayCommand(
            obj =>
            {
                if (!Routine.Confirm(PluggersRes.confirm_locus_delete, Common.Settings.EnableConfirmLocusAllDelete))
                    return;

                IList<Locus> locuses = (obj as IList<Object>).Cast<Locus>().ToList();
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    LocusHandler.Item.Delete(locuses);

                    foreach (Locus item in locuses.ToList())
                        ViewLocuses.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeleteLocusCommand" };

                }
                catch (Exception ex)
                {
                    LIteGL.Core.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, obj => ViewLocuses.Count > 0));

        /// <summary>
        /// Show synonym window
        /// </summary>
        private RelayCommand _ShowSynonymCommand;
        public RelayCommand ShowSynonymCommand => _ShowSynonymCommand ?? (_ShowSynonymCommand = new RelayCommand(
            obj =>
            {
                CreateDialog(new SynonymVM(ViewLocuses.CurrentItem as Locus)
                {
                    Caption = PluggersRes.synonym_name,
                    DialogType = DialogType.Modal,
                });

            }));

        private RelayCommand _ShowPopulationCommand;
        public RelayCommand ShowPopulationCommand => _ShowPopulationCommand ?? (_ShowPopulationCommand = new RelayCommand(
           obj =>
           {
               CreateDialog(new PopulationVM()
               {
                   Caption = PluggersRes.population_name,
                   DialogType = DialogType.Modal,
               });

           }));

        /// <summary>
        /// Upload locuses to Excel
        /// </summary>
        private RelayCommand _UploadExcelCommand;
        public RelayCommand UploadExcelCommand => _UploadExcelCommand ?? (_UploadExcelCommand = new RelayCommand(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    new ReportTemplates().LocusToExcel(Locuses.LocusOrderEx());
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }));

        /// <summary>
        /// Add allele 
        /// </summary>
        private RelayCommand _AddAlleleCommand;
        public RelayCommand AddAlleleCommand => _AddAlleleCommand ?? (_AddAlleleCommand = new RelayCommand(
            obj =>
            {
                CreateDialog(new AlleleDialogVM
                {
                    Caption = PluggersRes.allele_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                        try
                        {
                            Allele allele = new Allele
                            {
                                LocusId = (ViewLocuses.CurrentItem as Locus).Id,
                                Name = ((AlleleDialogVM)sender).Name.Replace(',', '.'),
                                Freq = Convert.ToDouble(((AlleleDialogVM)sender).Freq.Replace('.', ','))
                            };

#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                            // Update view
                            ViewAllelies.AddNewItem(allele);
                            ViewAllelies.CommitNew();
                            ViewAllelies.MoveCurrentTo(allele);
                            InteractionMsg = new InteractionMsg { Name = "AddAlleleCommand" };

                            LocusHandler.Item.AddAllele(allele);
                            SysMessage.Get.Start(new SysMessageInfo
                            {
                                MessageType = LIteGL.Core.Observer.MessageType.AddAllele,
                                obj = allele,
                            });

#endif

                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_allele_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
        /// Edit locus
        /// </summary>
        private RelayCommand _EditAlleleCommand;
        public RelayCommand EditAlleleCommand => _EditAlleleCommand ?? (_EditAlleleCommand = new RelayCommand(
            obj =>
            {
                if (obj is Allele allele)
                {
                    CreateDialog(new AlleleDialogVM(allele)
                    {
                        Caption = PluggersRes.allele_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {
                                // copying the object in case the method UpdateDb throws an exception
                                Allele copyAllele = allele.ShallowCopy;

                                copyAllele.Name = ((AlleleDialogVM)sender).Name;
                                copyAllele.Freq = Convert.ToDouble(((AlleleDialogVM)sender).Freq.Replace('.', ','));

#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                                allele.Name = copyAllele.Name;
                                allele.Freq = copyAllele.Freq;

                                // Update view
                                ViewAllelies.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditAlleleCommand" };

                                LocusHandler.Item.EditAllele(copyAllele);
                                SysMessage.Get.Start(new SysMessageInfo
                                {
                                    MessageType = LIteGL.Core.Observer.MessageType.EditAllele,
                                    obj = allele,
                                });
#endif
                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    LIteGL.Core.Common.UserMessage.Send(PluggersRes.message_allele_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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

            }, obj => ViewAllelies.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private RelayCommand _DeleteAlleleCommand;
        public RelayCommand DeleteAlleleCommand => _DeleteAlleleCommand ?? (_DeleteAlleleCommand = new RelayCommand(
            obj =>
            {
                if (!Routine.Confirm(PluggersRes.confirm_allele_delete, Common.Settings.EnableConfirmAlleleAllDelete))
                    return;

                IList<Allele> allelies = (obj as IList<Object>).Cast<Allele>().ToList();

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
#if TRIAL
                        new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                    // Update view
                    foreach (Allele item in allelies.ToList())
                        ViewAllelies.Remove(item);
                    InteractionMsg = new InteractionMsg { Name = "DeleteAlleleCommand" };

                    LocusHandler.Item.DeleteAllele(allelies);
                    SysMessage.Get.Start(new SysMessageInfo
                    {
                        MessageType = LIteGL.Core.Observer.MessageType.DeleteAllele,
                        obj = allelies

                    });
#endif

                }
                catch (Exception ex)
                {
                    LIteGL.Core.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, obj => ViewAllelies.Count > 0));

        #endregion

        public override void OnNext(SysMessageInfo value)
        {
            base.OnNext(value);
            switch (value.MessageType)
            {
                case LIteGL.Core.Observer.MessageType.EditAllele:
                case LIteGL.Core.Observer.MessageType.DeleteAllele:
                case LIteGL.Core.Observer.MessageType.AddAllele:
                case LIteGL.Core.Observer.MessageType.AddLocus:
                case LIteGL.Core.Observer.MessageType.EditLocus:
                case LIteGL.Core.Observer.MessageType.ClearMutation:
                    Mutations.Load();
                    break;
                default:
                    break;
            }
        }
    }
}
