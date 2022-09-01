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
using System.ComponentModel;
using LiteGL.Core.Extensions;
using LiteGL.Core.Environment;

namespace HelLocus
{
    public class HelLocusVM : BaseVM
    {
        public HelLocusVM(bool isObserver = true) : base(isObserver)
        {
            ViewLocuses = new CollectionViewSource { Source = Locuses }.View as ListCollectionView;
            ViewLocuses.CustomSort = new SortLocusesView();

            Allelies = new ObservableCollection<Allele>(Locuses.SelectMany(n => n.Allelies));
            ViewAllelies = new CollectionViewSource { Source = Allelies }.View as ListCollectionView;
            ViewAllelies.CustomSort = new SortAlleleView();
            ViewAllelies.Filter = IsLocusAlleles;

            ViewPopulation = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulation.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            
            ViewPopulation.CurrentChanged += ViewPopulation_CurrentChanged;
            ViewLocuses.CurrentChanged += ViewLocuses_CurrentChanged1;
            ViewPopulation.MoveCurrentTo(Populations.FirstOrDefault(n => n.Id == Common.Settings.PopulationId));
        }

        private bool IsPopulationLocus(object obj)
        {
            if (ViewPopulation.Count == 0 || ViewPopulation.CurrentItem == null)
                return false;
            return ((Locus)obj).PopId == ((Population)ViewPopulation.CurrentItem).Id;
        }
        private void ViewPopulation_CurrentChanged(object sender, EventArgs e)
        {
            ViewLocuses.Filter = IsPopulationLocus;
            ViewLocuses.MoveCurrentToFirst();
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
        public ObservableCollection<Locus> Locuses { get; set; } = new ObservableCollection<Locus>(Fb.Locus.Load());

        public ListCollectionView ViewAllelies { get; set; }
        public ObservableCollection<Allele> Allelies { get; set; }

        public ListCollectionView ViewPopulation { get; set; }
        public ObservableCollection<Population> Populations { get; set; } = new ObservableCollection<Population>(Population.Load());

        #endregion

        #region Commands

        private AllwaysExecCommand<object> _AddPopulationCommand;
        /// <summary>
        /// Add new populations
        /// </summary>
        public AllwaysExecCommand<object> AddPopulationCommand => _AddPopulationCommand ?? (_AddPopulationCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new GeneDialogVM
                {
                    Caption = PluggersRes.population_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            GeneDialogVM genForm = (GeneDialogVM)sender;

#if TRIAL
                            LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
#else
                            Population newPop = new Population { Name = genForm.Name };
                            int basePop = genForm.Other.CurrentItem is Population cur && cur != null ? cur.Id : 0;
                            Population.InsertDb(newPop, basePop);
                            
                            Locuses.Clear();
                            foreach (var item in Fb.Locus.Load())
                                Locuses.Add(item);
                            Allelies.Clear();
                            foreach (var item in Locuses.SelectMany(n => n.Allelies))
                                Allelies.Add(item);

                            // Update view
                            Populations.Add(newPop);
                            ViewPopulation.MoveCurrentTo(newPop);
                            InteractionMsg = new InteractionMsg { Name = "AddPopulationCommand" };
#endif

                            this.CloseDialog();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_pop_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },
                    OnCancel = (sender) =>
                    {
                        this.CloseDialog();
                    }
                });
            }, this
        ));

        private ActionCommand<Population> _EditPopulationCommand;
        /// <summary>
        /// Редактирование выбранной популяции
        /// </summary>
        public ActionCommand<Population> EditPopulationCommand => _EditPopulationCommand ?? (_EditPopulationCommand = new ActionCommand<Population>(this,
            population =>
            { 
                population.SetValue(WpfExtensions.IsEditItemProperty, true);
            }, obj => ViewPopulation.CurrentItem != null
        ));

        private ActionCommand<System.Collections.IList> _DeletePopulationCommand;
        public ActionCommand<System.Collections.IList> DeletePopulationCommand => _DeletePopulationCommand ?? (_DeletePopulationCommand = new ActionCommand<System.Collections.IList>(this,
            obj =>
            {
                if (Routine.Confirm(PluggersRes.confirm_pop_delete, Common.Settings.EnableConfirmAlleleAllDelete) == ConfirmResult.No)
                    return;

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    List<Population> populations = obj.Cast<Population>().ToList();

                    Population.DeleteDb(populations);

                    foreach (Population item in populations)
                        ViewPopulation.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeletePopulationCommand" };

                }
                catch (Exception ex)
                {
                    LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, obj => ViewPopulation.Count > 0));

        /// <summary>
        /// The locus moves up the list by one position. If CommandParametr > 0 - move down, else - move up
        /// </summary>
        private ActionCommand<object> _MoveUpLocusCommand;
        public ActionCommand<object> MoveUpLocusCommand => _MoveUpLocusCommand ?? (_MoveUpLocusCommand = new ActionCommand<object>(this,
            obj =>
            {
                MoveLocus(-1);
                InteractionMsg = new InteractionMsg { Name = "MoveUpLocusCommand" };
            }, obj => ViewLocuses.CurrentPosition > 0));

        /// <summary>
        /// The locus moves down the list by one position. If CommandParametr > 0 - move down, else - move up
        /// </summary>
        private ActionCommand<object> _MoveDownLocusCommand;
        public ActionCommand<object> MoveDownLocusCommand => _MoveDownLocusCommand ?? (_MoveDownLocusCommand = new ActionCommand<object>(this,
            obj =>
            {
                MoveLocus(1);
                InteractionMsg = new InteractionMsg { Name = "MoveDownLocusCommand" };
            },
            obj => ViewLocuses.Count > 0 && ViewLocuses.CurrentPosition < ViewLocuses.Count - 1));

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
        private AllwaysExecCommand<object> _AddLocusCommand;
        public AllwaysExecCommand<object> AddLocusCommand => _AddLocusCommand ?? (_AddLocusCommand = new AllwaysExecCommand<object>(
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

                            if (editLocusForm.Mutant != string.Empty)
                                Fb.Locus.UpdateMutation(locus, Convert.ToDouble(editLocusForm.Mutant.Replace('.', ',')));
                            else
                                Fb.Locus.MutationClear(locus.Id, PEnviron.CurrentId);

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

                            this.CloseDialog();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },
                    OnCancel = (sender) =>
                    {
                        this.CloseDialog();
                    }
                });
            }));

        /// <summary>
        /// Edit locus
        /// </summary>
        private ActionCommand<Locus> _EditLocusCommand;
        public ActionCommand<Locus> EditLocusCommand => _EditLocusCommand ?? (_EditLocusCommand = new ActionCommand<Locus>(this,
            locus =>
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
                                Fb.Locus.MutationClear(locus.Id, PEnviron.CurrentId);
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

                            this.CloseDialog();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },
                    OnCancel = (sender) =>
                    {
                        CloseDialog();
                    }
                });
            }, locus => ViewLocuses.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private ActionCommand<System.Collections.IList> _DeleteLocusCommand;
        public ActionCommand<System.Collections.IList> DeleteLocusCommand => _DeleteLocusCommand ?? (_DeleteLocusCommand = new ActionCommand<System.Collections.IList>(this,
            obj =>
            {
                if (Routine.Confirm(PluggersRes.confirm_locus_delete, Common.Settings.EnableConfirmLocusAllDelete) == ConfirmResult.No)
                    return;

                List<Locus> locuses = obj.Cast<Locus>().ToList();

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    LocusHandler.Item.Delete(locuses);

                    foreach (Locus item in locuses)
                        ViewLocuses.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeleteLocusCommand" };

                }
                catch (Exception ex)
                {
                    LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, obj => ViewLocuses.Count > 0));

        /// <summary>
        /// Show synonym window
        /// </summary>
        private AllwaysExecCommand<object> _ShowSynonymCommand;
        public AllwaysExecCommand<object> ShowSynonymCommand => _ShowSynonymCommand ?? (_ShowSynonymCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new SynonymVM(ViewLocuses.CurrentItem as Locus)
                {
                    Caption = PluggersRes.synonym_name,
                    DialogType = DialogType.Modal,
                });

            }));

        private AllwaysExecCommand<object> _ShowPopulationCommand;
        public AllwaysExecCommand<object> ShowPopulationCommand => _ShowPopulationCommand ?? (_ShowPopulationCommand = new AllwaysExecCommand<object>(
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
        private AllwaysExecCommand<object> _UploadExcelCommand;
        public AllwaysExecCommand<object> UploadExcelCommand => _UploadExcelCommand ?? (_UploadExcelCommand = new AllwaysExecCommand<object>(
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
        private AllwaysExecCommand<object> _AddAlleleCommand;
        public AllwaysExecCommand<object> AddAlleleCommand => _AddAlleleCommand ?? (_AddAlleleCommand = new AllwaysExecCommand<object>(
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
                            LocusHandler.Item.AddAllele(allele);
#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                            // Update view
                            ViewAllelies.AddNewItem(allele);
                            ViewAllelies.CommitNew();
                            ViewAllelies.MoveCurrentTo(allele);
                            InteractionMsg = new InteractionMsg { Name = "AddAlleleCommand" };

                            SysMessage.Get.Start(new SysMessageInfo
                            {
                                MessageType = LIteGL.Core.Observer.MessageType.AddAllele,
                                obj = allele,
                            });

#endif

                            this.CloseDialog();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_allele_unique, MessageBoxImage.Warning, ex.StackTrace, false);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },
                    OnCancel = (sender) =>
                    {
                        this.CloseDialog();
                    }
                });

            }));

        /// <summary>
        /// Edit locus
        /// </summary>
        private ActionCommand<Allele> _EditAlleleCommand;
        public ActionCommand<Allele> EditAlleleCommand => _EditAlleleCommand ?? (_EditAlleleCommand = new ActionCommand<Allele>(this,
            allele =>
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
                            LocusHandler.Item.EditAllele(copyAllele);

#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                            allele.Name = copyAllele.Name;
                            allele.Freq = copyAllele.Freq;
                            // Update view
                            ViewAllelies.Refresh();
                            InteractionMsg = new InteractionMsg { Name = "EditAlleleCommand" };

                            SysMessage.Get.Start(new SysMessageInfo
                            {
                                MessageType = LIteGL.Core.Observer.MessageType.EditAllele,
                                obj = allele,
                            });
#endif
                            this.CloseDialog();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_allele_unique, MessageBoxImage.Warning);
                            }
                            else
                                LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }

                    },
                    OnCancel = (sender) =>
                    {
                        this.CloseDialog();
                    }
                });

            }, allele => ViewAllelies.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private ActionCommand<System.Collections.IList> _DeleteAlleleCommand;
        public ActionCommand<System.Collections.IList> DeleteAlleleCommand => _DeleteAlleleCommand ?? (_DeleteAlleleCommand = new ActionCommand<System.Collections.IList>(this,
            obj =>
            {
                if (Routine.Confirm(PluggersRes.confirm_allele_delete, Common.Settings.EnableConfirmAlleleAllDelete) == ConfirmResult.No)
                    return;

                List<Allele> allelies = obj.Cast<Allele>().ToList();

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
#if TRIAL
                        new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                    // Update view
                    foreach (Allele item in allelies)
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
                    LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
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
