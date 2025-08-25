using AsteriskSnorreFood.Views;
using DevExpress.Mvvm;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AsteriskSnorreFood.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public UserControl CurrentView { get; set; }
        public MainWindow View { get; set; }
        public string SFTitle { get; set; }
        public MainWindowViewModel()
        {
            SetupScreen();
        }

        public void RefreshWindow()
        {
            SetupScreen();
            INotifyPropertyChanged view_modal_propertychanged = this as INotifyPropertyChanged;
            view_modal_propertychanged.RaisePropertiesChanged();
        }


        public void LoadUnpackingScreen(string doctype, string docno, string lineno,bool fromSalesOrder) {
            try
            {
                IsLoadingInProgress = true;
                RaisePropertyChanged("IsLoadingInProgress");
                Global.CurrentStation = ProductionStage.Repack;
                this.CurrentView = new UnPacking();
                var viewmodel = ((this.CurrentView as UnPacking).DataContext as UnPackingViewModel);
                viewmodel.DocType = doctype;
                viewmodel.DocNo = docno;
                viewmodel.LineNo = lineno;
                viewmodel.ShowBackButton = true;
                //viewmodel.FromPicking = fromPicking;
                viewmodel.FromSalesOrder = fromSalesOrder;
                viewmodel.ParentModel = this;
                try
                {
                    viewmodel.SetSerialPort();
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                viewmodel.Refresh();
                RaisePropertyChanged("CurrentView");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
           
        }

        public void LoadPickingScreen(string doctype, string docno,bool fromSalesOrder,int lineno)
        {

            try
            {
                IsLoadingInProgress = true;
                RaisePropertyChanged("IsLoadingInProgress");
                Global.CurrentStation = ProductionStage.Picking;
                this.CurrentView = new Picking();
                var viewmodel = ((this.CurrentView as Picking).DataContext as PickingViewModel);
                viewmodel.FromSalesOrder = fromSalesOrder;
                if (fromSalesOrder)
                {
                    viewmodel.ResetFilter(doctype, docno);
                }
                viewmodel.Refresh();
                viewmodel.SetSelectedLine(doctype, docno, lineno);
                viewmodel.ParentModel = this;
                RaisePropertyChanged("CurrentView");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
           
        }

        public void LoadFreshItemScreen(string doctype,string docno,bool processing_rqd,string classification,string lineno)
        {
            try
            {
                IsLoadingInProgress = true;
                RaisePropertyChanged("IsLoadingInProgress");
                Global.CurrentStation = ProductionStage.DirectDelivery;
                this.CurrentView = new FreshItem();
                var viewmodel = ((this.CurrentView as FreshItem).DataContext as FreshItemViewModel);
                viewmodel.ResetFilter(processing_rqd, doctype, docno, lineno, classification);
                viewmodel.ParentModel = this;
                try
                {
                    viewmodel.SetSerialPort();
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                } 
                RaisePropertyChanged("CurrentView");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
          
        }

        public void LoadOnlineScreen(string doctype, string docno)
        {
            try
            {
                IsLoadingInProgress = true;
                RaisePropertyChanged("IsLoadingInProgress");
                Global.CurrentStation = ProductionStage.Online;
                this.CurrentView = new OnlineItem();
                var viewmodel = ((this.CurrentView as OnlineItem).DataContext as OnlineItemViewModel);
                viewmodel.ResetFilter(doctype, docno);
                viewmodel.ParentModel = this; 
                RaisePropertyChanged("CurrentView");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        public void LoadSalesOrderScreen(string doctype,string docno)
        {
            IsLoadingInProgress = true;
            RaisePropertyChanged("IsLoadingInProgress");
            Global.CurrentStation = ProductionStage.SalesOrder;
            this.CurrentView = new SalesOrder();
            var viewmodel = ((this.CurrentView as SalesOrder).DataContext as SalesOrderViewModel);
            viewmodel.ParentModel = this; 
            viewmodel.SetSelectedLine(doctype, docno);
            RaisePropertyChanged("CurrentView");
        } 

        public void SetupScreen()
        {
            try
            {
                IsLoadingInProgress = true;
                RaisePropertyChanged("IsLoadingInProgress");
                if (Global.LoggedInEmployee != null)
                {
                    if (Global.CurrentStation == ProductionStage.Packing)
                    {
                        this.CurrentView = new Packing();
                        var viewmodel = ((this.CurrentView as Packing).DataContext as PackingViewModel);
                        viewmodel.ParentModel = this;
                        viewmodel.SetSerialPort();
                    }
                    else if (Global.CurrentStation == ProductionStage.Repack)
                    {
                        this.CurrentView = new UnPacking();
                        var viewmodel = ((this.CurrentView as UnPacking).DataContext as UnPackingViewModel);
                        viewmodel.ParentModel = this;
                        viewmodel.SetSerialPort();

                    }
                    else if (Global.CurrentStation == ProductionStage.FreshItem || Global.CurrentStation == ProductionStage.DirectDelivery)
                    {
                        this.CurrentView = new FreshItem();
                        var viewmodel = ((this.CurrentView as FreshItem).DataContext as FreshItemViewModel); 
                        viewmodel.ParentModel = this;
                        viewmodel.SetSerialPort();
                    }
                    else if (Global.CurrentStation == ProductionStage.RawMaterial)
                    {
                        this.CurrentView = new RawMaterial();
                        var viewmodel = ((this.CurrentView as RawMaterial).DataContext as RawMaterialViewModel);
                        viewmodel.ParentModel = this;
                        viewmodel.SetSerialPort();
                    }
                    else if (Global.CurrentStation == ProductionStage.Picking)
                    {
                        this.CurrentView = new Picking();
                        var viewmodel = ((this.CurrentView as Picking).DataContext as PickingViewModel);
                        viewmodel.ParentModel = this;
                    }
                    else
                    {
                        this.CurrentView = new SalesOrder();
                        var viewmodel = ((this.CurrentView as SalesOrder).DataContext as SalesOrderViewModel);
                        viewmodel.ParentModel = this;
                    }

                }
                else
                {
                    this.CurrentView = new Login();
                    ((this.CurrentView as Login).DataContext as LoginViewModel).ParentModel = this;
                }
                IsLoadingInProgress = false;
                RaisePropertyChanged("IsLoadingInProgress");
            }
            catch (Exception ex)
            {
                IsLoadingInProgress = false;
                RaisePropertyChanged("IsLoadingInProgress");
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
           
        }

        /// <summary>
        /// </summary>
        public bool IsLoadingInProgress { get; set; }

    }

}
