using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using MegaC.Reports;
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
using core = LIteGL.Core;

namespace LiteGL.ViewModels
{
    public class LocusVM : BaseVM, IObserverLg<MessageInfo>
    {
        public LocusVM(bool isModal = true) : base(isModal)
        {
            ViewLocuses = new CollectionViewSource { Source = Locuses }.View as ListCollectionView;
            ViewLocuses.CurrentChanged += (object sender, EventArgs e) => { IsSelectedLocus = ViewLocuses.CurrentItem != null; };
            ViewLocuses.SortDescriptions.Add(new SortDescription("AllowCalc", ListSortDirection.Descending));
            ViewLocuses.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));
        }

        #region Properties

        public string Title => Common.Res.LocusWindow_Title;
        private Locus _CurrentLocus => (Locus)ViewLocuses.CurrentItem;

        private Allele _CurrentAllele;
        public Allele CurrentAllele
        {
            get => _CurrentAllele;
            set
            {
                if (_CurrentAllele == value)
                    return;
                _CurrentAllele = value;
                OnPropertyChanged("CurrentAllele");
            }
        }

        private bool _IsSelectedLocus = false;
        public bool IsSelectedLocus { get => _IsSelectedLocus; set { _IsSelectedLocus = value; OnPropertyChanged("IsSelectedLocus"); } }

        /// <summary>
        /// Список локусов
        /// </summary>
        private ObservableCollection<Locus> _Locuses = new ObservableCollection<Locus>(Fb.Locus.Load());
        public ObservableCollection<Locus> Locuses
        {
            get => _Locuses;
            set { _Locuses = value; OnPropertyChanged("Locuses"); }
        }
        public ICollectionView ViewLocuses { get; set; }

        #endregion

        #region Commands

        private AllwaysExecCommand<object> _ToExcelCommand;
        public AllwaysExecCommand<object> ToExcelCommand =>
            _ToExcelCommand ?? (_ToExcelCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                new ReportTemplates().LocusToExcel(Locuses.LocusOrderEx());
            }));

        private AllwaysExecCommand<object> _ShowSynWindowsCommand;
        public AllwaysExecCommand<object> ShowSynWindowsCommand =>
            _ShowSynWindowsCommand ?? (_ShowSynWindowsCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new SynonymVM()
                {
                    Caption = Common.Res.LocusWindow_Synonym,

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            }));

        /// <summary>
        /// Локус перемещается вверх по списку
        /// </summary>
        /// <returns></returns>
        private AllwaysExecCommand<object> _UpLocusCommand;
        public AllwaysExecCommand<object> UpLocusCommand =>
            _UpLocusCommand ?? (_UpLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Locus old = _CurrentLocus;
                ViewLocuses.MoveCurrentToPrevious();

                if (!ViewLocuses.IsCurrentBeforeFirst)
                    LocusHandler.Item.Move(old, _CurrentLocus);
                else
                    ViewLocuses.MoveCurrentTo(old);
            }));

        /// <summary>
        /// Локус перемещается вниз по списку
        /// </summary>
        private AllwaysExecCommand<object> _DownLocusCommand;
        public AllwaysExecCommand<object> DownLocusCommand =>
            _DownLocusCommand ?? (_DownLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Locus old = _CurrentLocus;
                ViewLocuses.MoveCurrentToNext();

                if (!ViewLocuses.IsCurrentAfterLast)
                    LocusHandler.Item.Move(old, _CurrentLocus);
                else
                    ViewLocuses.MoveCurrentTo(old);
            }));

        /// <summary>
        /// Создание нового локуса
        /// </summary>
        private AllwaysExecCommand<object> _AddLocusCommand;
        public AllwaysExecCommand<object> AddLocusCommand =>
            _AddLocusCommand ?? (_AddLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new LocusDialogVM
                {
                    Caption = Common.Res.LocusWindow_LocusAdd,
                    AllowCalculate = true,
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            Locus locus = new Locus()
                            {
                                Name = ((LocusDialogVM)sender).LocusName,
                                AllowCalc = ((LocusDialogVM)sender).AllowCalculate,
                                MinFreq = Convert.ToDouble(((LocusDialogVM)sender).MinFreq.Replace('.', ','))
                            };
#if TRIAL
                            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                            LocusHandler.Item.Add(locus);
#endif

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
        /// Редактируется существующий локус
        /// </summary>
        /// <returns>Команда редактирования нового локуса</returns>
        private AllwaysExecCommand<object> _EditLocusCommand;
        public AllwaysExecCommand<object> EditLocusCommand =>
            _EditLocusCommand ?? (_EditLocusCommand = new AllwaysExecCommand<object>(
                obj =>
                {
                    CreateDialog(new LocusDialogVM
                    {
                        Caption = Common.Res.LocusWindow_LocusEdit,
                        LocusName = _CurrentLocus.Name,
                        MinFreq = _CurrentLocus.MinFreq.ToString(),
                        AllowCalculate = _CurrentLocus.AllowCalc,
                        IsEnabled = false,

                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Wait;
                            try
                            {
                                LocusDialogVM ldvm = sender as LocusDialogVM;

#if TRIAL
                                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
                                LocusHandler.Item.Edit(new Locus
                                {
                                    Id = _CurrentLocus.Id,
                                    Name = ldvm.LocusName,
                                    AllowCalc = ldvm.AllowCalculate,
                                    MinFreq = Convert.ToDouble(ldvm.MinFreq.Replace('.', ',')),
                                    Ord = _CurrentLocus.Ord
                                });
#endif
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
        /// Удаление существующего локса
        /// </summary>
        /// <returns>Комнда для удаления локуса</returns>
        private AllwaysExecCommand<List<Locus>> deleteLocusCommand;
        public AllwaysExecCommand<List<Locus>> DeleteLocusCommand =>
            deleteLocusCommand ?? (deleteLocusCommand = new AllwaysExecCommand<List<Locus>>(
                locus =>
                {
                    int curPos = ViewLocuses.CurrentPosition;

                    if (Routine.Confirm(
                        locus.Count > 1 ? String.Format(Common.Res.MessageDeleteAlleles, locus.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                            : String.Format(Common.Res.MessageDeleteLocus, locus[0].Name),
                        Common.Settings.EnableConfirmLocusDelete) == ConfirmResult.None)
                    {
#if TRIAL
                        core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning);
#endif
                        return;
                    }
                    else
                    {
#if TRIAL
                        core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning);
#endif
                        LocusHandler.Item.Delete(locus);
                    }

                    Common.Routing.SetListPosition(curPos, ViewLocuses);

                }));

        /// <summary>
        /// К выбранному локусу добавляется новая аллель
        /// </summary>
        private AllwaysExecCommand<object> _AddAlleleCommand;
        public AllwaysExecCommand<object> AddAlleleCommand =>
            _AddAlleleCommand ?? (_AddAlleleCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new AlleleDialogVM
                {
                    Caption = Common.Res.LocusWindow_AlleleAdd,
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            Allele allele = new Allele()
                            {
                                LocusId = _CurrentLocus.Id,
                                Name = ((AlleleDialogVM)sender).AlleleName.Replace(',', '.'),
                                Freq = Convert.ToDouble(((AlleleDialogVM)sender).AlleleFreq.Replace('.', ','))
                            };

#if TRIAL
                            core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning)
#else
                            LocusHandler.Item.AddAllele(allele);
#endif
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
        /// Вызывается форма редактирования аллеля выбранного локуса
        /// </summary>
        private AllwaysExecCommand<Allele> _EditAlleleCommand;
        public AllwaysExecCommand<Allele> EditAlleleCommand =>
            _EditAlleleCommand ?? (_EditAlleleCommand = new AllwaysExecCommand<Allele>(
            allele =>
            {
                CreateDialog(new AlleleDialogVM
                {
                    Caption = Common.Res.LocusWindow_AlleleEdit,
                    AlleleName = allele.Name,
                    AlleleFreq = allele.Freq.ToString(),
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            AlleleDialogVM avm = (AlleleDialogVM)sender;
                            string name = avm.AlleleName.Replace(',', '.');
                            double freq = Convert.ToDouble(avm.AlleleFreq.Replace('.', ','));
#if TRIAL
                            core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning)                            
#else
                            try
                            {
                                LocusHandler.Item.EditAllele(new Allele { Id = allele.Id, Name = name, Freq = freq, LocusId = allele.LocusId });
                                sender.CloseDialog();

                            }
                            catch (Exception e)
                            {
                                if (e.Message.Contains("Unknown allele"))
                                {
                                    core.Common.UserMessage.Send(Common.Res.LocusWindow_UA_ChangeFreq, MessageBoxImage.Warning);
                                    avm.AlleleFreq = allele.Freq.ToString();
                                }
                            }
#endif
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
        /// Выбранная аллель удаляется из выбранного локуса
        /// </summary>
        private AllwaysExecCommand<List<Allele>> _DeleteAlleleCommand;
        public AllwaysExecCommand<List<Allele>> DeleteAlleleCommand =>
            _DeleteAlleleCommand ?? (_DeleteAlleleCommand = new AllwaysExecCommand<List<Allele>>(
            allele =>
            {
                if (Routine.Confirm(
                    allele.Count > 1 ? String.Format(Common.Res.MessageDeleteAlleles, allele.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                        : String.Format(Common.Res.MessageDeleteAllele, allele[0].Name),
                        Common.Settings.EnableConfirmAlleleDelete
                    ) == ConfirmResult.None)
                {
#if TRIAL
                    core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning)   
#endif
                    return;
                }
                else
                {
#if TRIAL
                    core.Common.UserMessage.Send(Common.Res.TrialWindow_DontSave, MessageBoxImage.Warning)   
#endif
                    LocusHandler.Item.DeleteAllele(allele);
                }
            }));

        /// <summary>
        /// Вызов справки
        /// </summary>
        private AllwaysExecCommand<object> _HelpCommand;
        public AllwaysExecCommand<object> HelpCommand => _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Locus);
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
                case MessageType.AddLocus:
                    addLocus(value);
                    break;
                case MessageType.DeleteLocus:
                    deleteLocus(value);
                    break;
                case MessageType.EditLocus:
                    editLocus(value);
                    break;
                case MessageType.OrderLocus:
                    moveLocus(value);
                    break;
                case MessageType.AddAllele:
                    addAllele(value);
                    break;
                case MessageType.EditAllele:
                    editAllele(value);
                    break;
                case MessageType.DeleteAllele:
                    deleteAllele(value);
                    break;
                default:
                    break;
            }
        }

        private void addLocus(MessageInfo value)
        {
            Locus l = new Locus((Locus)value.obj);
            _Locuses.Add(l);
            ViewLocuses.MoveCurrentTo(l);
        }
        private void editLocus(MessageInfo value)
        {
            Locus eLocus = (Locus)value.obj;
            Locus l = _Locuses.Where(n => n.Id == eLocus.Id).First();
            l.Name = eLocus.Name;
            l.AllowCalc = eLocus.AllowCalc;
            l.MinFreq = eLocus.MinFreq;
            foreach (Allele item in l.Allelies.Where(n => n.Unknown == 1))
                item.Freq = eLocus.MinFreq;

            ViewLocuses.Refresh();
        }
        private void deleteLocus(MessageInfo value)
        {
            Locus locus = _Locuses.Where(n => n.Id == ((Locus)value.obj).Id).First();
            _Locuses.Remove(locus);
        }
        private void moveLocus(MessageInfo value)
        {
            Locus l = _Locuses.Where(n => n.Id == (new Locus((Locus)value.obj)).Id).First();
            Locus l1 = _Locuses.Where(n => n.Id == (new Locus((Locus)value.obj1)).Id).First();
            int oldOrd = l.Ord;
            l.Ord = l1.Ord;
            l1.Ord = oldOrd;
            ViewLocuses.Refresh();
            ViewLocuses.MoveCurrentTo(l);
        }
        private void addAllele(MessageInfo value)
        {
            Allele allele = new Allele((Allele)value.obj);
            _Locuses.Where(n => n.Id == allele.LocusId).FirstOrDefault().Allelies.Add(allele);
        }
        private void editAllele(MessageInfo value)
        {
            Allele eAllele = (Allele)value.obj;
            Allele allele = _Locuses.Where(n => n.Id == eAllele.LocusId).FirstOrDefault().Allelies.Where(n => n.Id == eAllele.Id).FirstOrDefault();
            allele.Name = eAllele.Name;
            allele.Freq = eAllele.Freq;
            ViewLocuses.Refresh();
        }
        private void deleteAllele(MessageInfo value)
        {
            Allele dAllele = (Allele)value.obj;
            Allele allele = _Locuses.Where(n => n.Id == dAllele.LocusId).FirstOrDefault().Allelies.Where(n => n.Id == dAllele.Id).FirstOrDefault();
            _Locuses.Where(n => n.Id == dAllele.LocusId).FirstOrDefault().Allelies.Remove(allele);
            ViewLocuses.Refresh();
        }

        #endregion
    }
}
