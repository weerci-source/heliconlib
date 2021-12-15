using HelLocus.MVVM;
using HLibCore;
using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Observer;
using HLibCore.Ordinary;
using HLibCore.Reports;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public ObservableCollection<Locus> Locuses { get; } = Locus.Load();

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
                Locus.Move(fromItem, toItem);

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
                    Caption = Res.locus_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                        try
                        {
                            Locus locus = new Locus()
                            {
                                Name = ((EditLocusDialogVM)sender).LocusName,
                                IsCalc = ((EditLocusDialogVM)sender).AllowCalculate,
                                MinFreq = Convert.ToDouble(((EditLocusDialogVM)sender).MinFreq.Replace('.', ',')),
                                Population = ((EditLocusDialogVM)sender).ViewPopulations.CurrentItem as Population,
                                Mutation = Convert.ToDouble(((EditLocusDialogVM)sender).Mutant.Replace('.', ','))
                            };

                            Locus.InsertDb(locus);

                            // Update view
                            Locuses.Add(locus);
                            ViewLocuses.MoveCurrentTo(locus);
                            InteractionMsg = new InteractionMsg { Name = "AddLocusCommand" };

                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                Common.UserMessage.Send(Res.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
                        Caption = Res.locus_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {
                                // copying the object in case the method UpdateDb throws an exception
                                Locus copyLocus = locus.ShallowCopy;


                                copyLocus.Name = ((EditLocusDialogVM)sender).LocusName;
                                copyLocus.IsCalc = ((EditLocusDialogVM)sender).AllowCalculate;
                                copyLocus.MinFreq = Convert.ToDouble(((EditLocusDialogVM)sender).MinFreq.Replace('.', ','));
                                copyLocus.Population = ((EditLocusDialogVM)sender).ViewPopulations.CurrentItem as Population;
                                copyLocus.Mutation = Convert.ToDouble(((EditLocusDialogVM)sender).Mutant.Replace('.', ','));

                                Locus.UpdateDb(copyLocus);

                                locus.Name = copyLocus.Name;
                                locus.IsCalc = copyLocus.IsCalc;
                                locus.MinFreq = copyLocus.MinFreq;
                                locus.Population = copyLocus.Population;
                                locus.Mutation = copyLocus.Mutation;

                                // Update view
                                ViewLocuses.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditLocusCommand" };

                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    Common.UserMessage.Send(Res.message_locus_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
            }, obj => ViewLocuses.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private RelayCommand _DeleteLocusCommand;
        public RelayCommand DeleteLocusCommand => _DeleteLocusCommand ?? (_DeleteLocusCommand = new RelayCommand(
            obj =>
            {
                if (!Routine.Confirm(Res.confirm_locus_delete, Settings.Get.ConfirtLocusDelete))
                    return;

                IList<Locus> locuses = (obj as IList<Object>).Cast<Locus>().ToList();
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    Locus.DeleteDb(locuses.ToList());

                    foreach (Locus item in locuses.ToList())
                        ViewLocuses.Remove(item);

                    InteractionMsg = new InteractionMsg { Name = "DeleteLocusCommand" };

                }
                catch (Exception ex)
                {
                    Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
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
                    Caption = Res.synonym_name,
                    DialogType = DialogType.Modal,
                });

            }));

        private RelayCommand _ShowPopulationCommand;
        public RelayCommand ShowPopulationCommand => _ShowPopulationCommand ?? (_ShowPopulationCommand = new RelayCommand(
           obj =>
           {
               CreateDialog(new PopulationVM()
               {
                   Caption = Res.population_name,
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
                    IEnumerable<Locus> locuses = ViewLocuses.SourceCollection.Cast<Locus>();

                    string[,] body = new string[ViewLocuses.Count, locuses.Select(n => n.Allelies.Count()).Max()];

                    int i = 0;
                    foreach (var l in locuses)
                    {
                        int j = 0;
                        foreach (var item in l.Allelies.OrderBy(n => n.Ord))
                            body[i, j++] = $"{ item.Name} = {item.Freq}";
                        i++;
                    }

                    string[] rows = locuses.Select(n => n.Name).ToArray();

                    if (ReportCommon.SaveExcelTemplateToFile(Settings.Get.CommonExcelTemplate))
                    {
                        new ReportToExcel().UpLoad(rows, null, body);
                    }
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
                    Caption = Res.allele_add,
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

                            Allele.InsertDb(allele);

                            // Update view
                            ViewAllelies.AddNewItem(allele);
                            ViewAllelies.CommitNew();
                            ViewAllelies.MoveCurrentTo(allele);
                            InteractionMsg = new InteractionMsg { Name = "AddAlleleCommand" };

                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            if (ex.Message.Contains("UNIQUE"))
                            {
                                Common.UserMessage.Send(Res.message_allele_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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
                        Caption = Res.allele_edit,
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

                                Allele.UpdateDb(copyAllele);

                                allele.Name = copyAllele.Name;
                                allele.Freq = copyAllele.Freq;
                                    
                                // Update view
                                ViewAllelies.Refresh();
                                InteractionMsg = new InteractionMsg { Name = "EditAlleleCommand" };

                                this.Close();
                            }
                            catch (Exception ex)
                            {
                                if (ex.Message.Contains("UNIQUE"))
                                {
                                    Common.UserMessage.Send(Res.message_allele_unique, MessageBoxImage.Warning, ex.StackTrace, false);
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

            }, obj => ViewAllelies.Count > 0));

        /// <summary>
        /// Delete locuses
        /// </summary>
        private RelayCommand _DeleteAlleleCommand;
        public RelayCommand DeleteAlleleCommand => _DeleteAlleleCommand ?? (_DeleteAlleleCommand = new RelayCommand(
            obj =>
            {
                if (!Routine.Confirm(Res.confirm_allele_delete, Settings.Get.ConfirmAlleleDelete))
                    return;

                IList<Allele> allelies = (obj as IList<Object>).Cast<Allele>().ToList();

                    Mouse.OverrideCursor = Cursors.Wait;
                    try
                    {
                        Allele.DeleteDb(allelies.ToList());

                        // Update view
                        foreach (Allele item in allelies.ToList())
                            ViewAllelies.Remove(item);
                        InteractionMsg = new InteractionMsg { Name = "DeleteAlleleCommand" };

                    }
                    catch (Exception ex)
                    {
                        Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
            }, obj => ViewAllelies.Count > 0));

        #endregion

    }
}
