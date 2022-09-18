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
using vm = LiteGL.ViewModels;

namespace HelLocus
{
    public class HelLocusVM : BaseVM, IEnviron
    {
        public HelLocusVM(bool isObserver = true) : base(isObserver)
        {
            ViewPopulation = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulation.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));

            ViewLocuses = new CollectionViewSource { Source = Locuses }.View as ListCollectionView;
            ViewLocuses.CustomSort = new SortLocusesView();

            Allelies = new ObservableCollection<Allele>(Locuses.SelectMany(n => n.Allelies));
            ViewAllelies = new CollectionViewSource { Source = Allelies }.View as ListCollectionView;
            ViewAllelies.CustomSort = new SortAlleleView();
            ViewAllelies.Filter = IsLocusAlleles;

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
            if (ViewPopulation.CurrentItem is Population p)
                PEnviron.CurrentId = (ViewPopulation.CurrentItem as Population).Id;

            ViewLocuses.CustomSort = new SortLocusesView();
            ViewLocuses.MoveCurrentToFirst();
        }

        private bool IsLocusAlleles(object obj)
        {
            if (ViewLocuses.Count == 0 || ViewLocuses.CurrentItem == null || ViewPopulation.CurrentItem == null)
                return false;
            Allele allele = (Allele)obj;
            Population pop = (Population)ViewPopulation.CurrentItem;
            return allele.LocusId == ((Locus)ViewLocuses.CurrentItem).Id && allele.PopAllele.PopId == pop.Id;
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
                            LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                            Population newPop = new Population { Name = genForm.Name };
                            int basePop = genForm.Other.CurrentItem is Population cur && cur != null ? cur.Id : 0;
                            Population.InsertDb(newPop, basePop);
                            RefreshLocusAllele();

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

        private void RefreshLocusAllele()
        {

            Locuses.Clear();
            foreach (var item in Fb.Locus.Load())
                Locuses.Add(item);

            Allelies.Clear();
            foreach (var item in Locuses.SelectMany(n => n.Allelies))
                Allelies.Add(item);
        }

        private ActionCommand<string> _EditPopulationCommand;
        /// <summary>
        /// Редактирование выбранной популяции
        /// </summary>
        public ActionCommand<string> EditPopulationCommand => _EditPopulationCommand ?? (_EditPopulationCommand = new ActionCommand<string>(this,
            name =>
            {
#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                if (ViewPopulation.CurrentItem is Population p)
                {
                    Population.UpdateDb(new Population { Id = p.Id, Name = name });
                }
                
#endif
            }, obj => ViewPopulation.CurrentItem != null
        ));

        private ActionCommand<System.Collections.IList> _DeletePopulationCommand;
        public ActionCommand<System.Collections.IList> DeletePopulationCommand => _DeletePopulationCommand ?? (_DeletePopulationCommand = new ActionCommand<System.Collections.IList>(this,
            obj =>
            {
                List<Population> populations = obj.Cast<Population>().ToList();
                if (populations.FirstOrDefault(n => n.Id == Common.Settings.PopulationId) != null)
                {
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.error_do_not_delete_default_population, MessageBoxImage.Warning);
                    return;
                }

                if (Routine.Confirm(PluggersRes.confirm_pop_delete, Common.Settings.EnableConfirmAlleleAllDelete) == ConfirmResult.No)
                    return;

                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                    Population.DeleteDb(populations);

                    foreach (Population item in populations)
                        ViewPopulation.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeletePopulationCommand" };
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
            }, obj => ViewPopulation.Count > 0));

        private AllwaysExecCommand<object> _ImportPopulationCommand;
        /// <summary>
        /// Импорт популяции из файла
        /// </summary>
        public AllwaysExecCommand<object> ImportPopulationCommand => _ImportPopulationCommand ?? (_ImportPopulationCommand = new AllwaysExecCommand<object>(
            obj => 
            {
#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_import_export, MessageBoxImage.Warning);
#else
                Dialog = new vm.OpenFileDialogVM
                {
                    Title = PluggersRes.pop_import,
                    Filter = "Project files (*.ppl)|*.ppl|All files (*.*)|*.*",
                    Multiselect = false,
                    DialogType = DialogType.Modal,
                };
                if (Dialog is vm.OpenFileDialogVM ofd && ofd.Result == true)
                {
                    Population p = Population.LoadFromFile(ofd.FileName);

                    RefreshLocusAllele();

                    // Update view
                    Populations.Add(p);
                    ViewPopulation.MoveCurrentTo(p);
                    InteractionMsg = new InteractionMsg { Name = "AddPopulationCommand" };
                }
#endif            
            }));

        private ActionCommand<Population> _ExportPopulationCommand;
        /// <summary>
        /// Редактирование выбранной популяции
        /// </summary>
        public ActionCommand<Population> ExportPopulationCommand => _ExportPopulationCommand ?? (_ExportPopulationCommand = new ActionCommand<Population>(this,
            population =>
            {
#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_import_export, MessageBoxImage.Warning);
#else
                Dialog = new vm.SaveFileDialogVM
                {
                    Title = PluggersRes.pop_export,
                    FileName = population.Name,
                    Filter = "Project files (*.ppl)|*.ppl|All files (*.*)|*.*",
                    Multiselect = false,
                    DialogType = DialogType.Modal,
                };
                if (Dialog is vm.SaveFileDialogVM ofd && ofd.Result == true)
                {
                    population.Locuses = Locuses.Where(n=>n.PopId == PEnviron.CurrentId).ToList();
                    population.SaveToFile(ofd.FileName);
                    LIteGL.Core.Common.UserMessage.SendAsync(string.Format(PluggersRes.message_export_population, ofd.FileName), MessageBoxImage.Warning);
                }
#endif
            }, obj => ViewPopulation.CurrentItem != null
        ));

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
                                PopLocus = new PopLocus
                                {   
                                    IsCalc = editLocusForm.AllowCalculate,
                                    MinFreq = Convert.ToDouble(editLocusForm.MinFreq.Replace('.', ',')),
                                    Mutant = editLocusForm.Mutant.Length == 0 ? 1 : Convert.ToDouble(editLocusForm.Mutant.Replace('.', ','))
                                },
                                PopId = PEnviron.CurrentId
                            };
#if TRIAL
                            LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                            LocusHandler.Item.Add(locus);

                            if (editLocusForm.Mutant != string.Empty)                            
                                Fb.Locus.UpdateMutation(locus.Id, locus.Mutant);
                            else
                                Fb.Locus.UpdateMutation(locus.Id, 1);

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
                            LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                            copyLocus.Name = editLocusForm.LocusName;
                            copyLocus.PopLocus.IsCalc = editLocusForm.AllowCalculate;
                            copyLocus.PopLocus.MinFreq = Convert.ToDouble(editLocusForm.MinFreq.Replace('.', ','));
                            copyLocus.PopLocus.Mutant = ((EditLocusDialogVM)sender).Mutant.Length == 0 ? 1 : Convert.ToDouble(((EditLocusDialogVM)sender).Mutant.Replace('.', ','));

                            LocusHandler.Item.Edit(copyLocus);

                            if (editLocusForm.Mutant == string.Empty)
                            {
                                Fb.Locus.UpdateMutation(locus.Id, 1);
                                SysMessage.Get.Start(new SysMessageInfo
                                {
                                    MessageType = LIteGL.Core.Observer.MessageType.ClearMutation,
                                    obj = locus,
                                });
                            }
                            else
                                Fb.Locus.UpdateMutation(locus.Id, copyLocus.PopLocus.Mutant);


                            Locuses.Where(n=>n.Name == locus.Name).ToList().ForEach(n=>n.Name = copyLocus.Name);

                            // Update view
                            ViewLocuses.Refresh();
                            InteractionMsg = new InteractionMsg { Name = "EditLocusCommand" };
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

#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                    LocusHandler.Item.Delete(locuses);

                    foreach (Locus item in locuses)
                        ViewLocuses.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeleteLocusCommand" };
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
                    new ReportTemplates().LocusToExcel(Locuses.Where(n=>n.PopId == PEnviron.CurrentId).LocusOrderEx());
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
                                PopAllele = new PopAllele { Freq = Convert.ToDouble(((AlleleDialogVM)sender).Freq.Replace('.', ',')), PopId = PEnviron.CurrentId }
                            };
                            LocusHandler.Item.AddAllele(allele);
#if TRIAL
                            LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                            // Update view
                            ViewAllelies.AddNewItem(allele);
                            ViewAllelies.CommitNew();
                            ViewAllelies.MoveCurrentTo(allele);
                            InteractionMsg = new InteractionMsg { Name = "AddAlleleCommand" };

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
#if TRIAL
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else
                            // copying the object in case the method UpdateDb throws an exception
                            Allele copyAllele = allele.ShallowCopy;

                            copyAllele.Name = ((AlleleDialogVM)sender).Name;
                            copyAllele.PopAllele.Freq = Convert.ToDouble(((AlleleDialogVM)sender).Freq.Replace('.', ','));
                            LocusHandler.Item.EditAllele(copyAllele);

                            Allelies.Where(n => n.Id == allele.Id).ToList().ForEach(n => { n.Name = copyAllele.Name; n.Freq = copyAllele.Freq; }) ;
                            
                            // Update view
                            ViewAllelies.Refresh();
                            InteractionMsg = new InteractionMsg { Name = "EditAlleleCommand" };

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
                    LIteGL.Core.Common.UserMessage.SendAsync(PluggersRes.message_trial_data_modification, MessageBoxImage.Warning);
#else

                    LocusHandler.Item.DeleteAllele(allelies);

                    // Update view
                    foreach (Allele item in allelies)
                        ViewAllelies.Remove(item);
                    InteractionMsg = new InteractionMsg { Name = "DeleteAlleleCommand" };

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
                case LIteGL.Core.Observer.MessageType.AddPopulation:
                case LIteGL.Core.Observer.MessageType.DeletePopulation:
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

        public void SetEnviron()
        {
            PEnviron.CurrentId = Common.Settings.PopulationId;
        }
    }
}
