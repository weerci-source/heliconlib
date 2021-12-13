using HLibCore;
using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Observer;
using HLibCore.Ordinary;
using LiteGL.CommonSet;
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
    public class PopulationVM : BaseVM
    {
        public PopulationVM() : base(true)
        {
            ViewPopulation = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulation.CustomSort = new SortPopulationView();
        }

        #region Properties
        
        public ListCollectionView ViewPopulation { get; set; }

        public ObservableCollection<Population> Populations { get; } = Population.Load();

        #endregion

        #region Commands

        /// <summary>
        /// Add new population
        /// </summary>
        private RelayCommand _AddPopulationCommand;
        public RelayCommand AddPopulationCommand => _AddPopulationCommand ?? (_AddPopulationCommand = new RelayCommand(
            obj =>
            {
                CreateDialog(new PopulationDialogVM()
                {
                    Caption = PluggersRes.population_add,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                        try
                        {
                            Population population = new Population
                            {
                                Name = ((PopulationDialogVM)sender).Name,
                            };

                            Population.InsertDb(population);

                            sender.Close();
                        }
                        catch (Exception ex)
                        {
                            HLibCore.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }

                        this.Close();
                    },
                    OnCancel = (sender) =>
                    {
                        this.Close();
                    }
                });
            }));


        /// <summary>
        /// Edit population
        /// </summary>
        private RelayCommand _EditPopulationCommand;
        public RelayCommand EditPopulationCommand => _EditPopulationCommand ?? (_EditPopulationCommand = new RelayCommand(
            obj =>
            {
                if (obj is Population population)
                {
                    CreateDialog(new PopulationDialogVM(population)
                    {
                        Caption = PluggersRes.population_edit,
                        DialogType = DialogType.Modal,
                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                            try
                            {
                                population.Name = ((PopulationDialogVM)sender).Name;
                                Population.UpdateDb(population);

                                sender.Close();
                            }
                            catch (Exception ex)
                            {
                                HLibCore.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }

                            this.Close();
                        },
                        OnCancel = (sender) =>
                        {
                            this.Close();
                        }
                    });
                }
            }));

        /// <summary>
        /// Delete population
        /// </summary>
        private RelayCommand _DeletePopulationCommand;
        public RelayCommand DeletePopulationCommand => _DeletePopulationCommand ?? (_DeletePopulationCommand = new RelayCommand(
            obj =>
            {
                if (obj is IEnumerable<Population> popilations)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    try
                    {
                        Population.DeleteDb(popilations.ToList());
                    }
                    catch (Exception ex)
                    {
                        HLibCore.Common.UserMessage.Send(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }
            }));

        #endregion

        #region Observer
        public override void OnNext(SysMessageInfo value)
        {
            base.OnNext(value);
            switch (value.MessageType)
            {
                case MessageType.AddPopulation:
                    Population s = (Population)value.obj;
                    Populations.Add(s);
                    ViewPopulation.MoveCurrentTo(s);
                    break;
                case MessageType.EditPopulation:
                    ViewPopulation.Refresh();
                    break;
                case MessageType.DeletePopulation:
                    if (value.obj is IList<Population> populations)
                        foreach (Population item in populations)
                            ViewPopulation.Remove(item);
                    break;
                default:
                    break;
            }
        }
        #endregion

    }
}
