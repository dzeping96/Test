using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_ItemPickInsert_Service;
using AsteriskSnorrefood.Service.WS_Sales_Line_Service;
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using DevExpress.XtraReports.UI;
using netoaster;
using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Effects;

namespace AsteriskSnorreFood.ViewModels
{
    public class PickingViewModel : BaseModel
    {
        private WareHousePickListBiz Obj { get; set; }
        private WareHouseItemPickBiz ObjPicked { get; set; }
        private PrintPickedCartonBiz ObjPickedCarton { get; set; }

        public ObservableCollection<WS_WH_Pick_List> OrderLines { get; set; }
        public ObservableCollection<WS_WH_ItemPick> PickedLines { get; set; }
        public WS_WH_Pick_List SelectedLine { get; set; }
        public string DocNo { get; set; }
        public string DocType { get; set; }
        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        public ICommand PrintCustomerCommand { get; private set; }
        public ICommand PrintCartonLabelCommand { get; private set; }

        public string PickingOption { get; set; }
        public bool IsFocused { get; set; }
        public bool FromSalesOrder { get; set; }

        public PickingViewModel()
        {
            PickingOption = "Full Carton";
            Obj = new WareHousePickListBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjPicked = new WareHouseItemPickBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjPickedCarton = new PrintPickedCartonBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            OrderLines = new ObservableCollection<WS_WH_Pick_List>();
            PickedLines = new ObservableCollection<WS_WH_ItemPick>();

            //RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            DeleteDetailCommand = new DelegateCommand<WS_WH_ItemPick>(DeleteDetail);
            PrintCustomerCommand = new DelegateCommand(PrintCustomer);
            PrintCartonLabelCommand = new DelegateCommand<WS_WH_ItemPick>(PrintCartonLabel);
            //BindOrderGrid();
            //SetViewLoad();
            //Refresh();
        }

        private void BindOrderGrid()
        {
            try
            {
                var orders = Obj.GetMultiple(DocNo);
                OrderLines = new ObservableCollection<WS_WH_Pick_List>();
                foreach (var item in orders)
                {
                    OrderLines.Add(item);
                }
                SelectedLine = OrderLines.FirstOrDefault();
                RaisePropertyChanged("OrderLines");
                RaisePropertyChanged("SelectedLine");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        private bool _ShowBackButton;
        public bool ShowBackButton
        {
            get { return _ShowBackButton; }
            set
            {
                _ShowBackButton = value;
                RaisePropertyChanged("ShowBackButton");
            }
        }

        public void ResetFilter(string doctype, string docno)
        {
            ShowBackButton = true;
            DocNo = docno;
            DocType = doctype;
            Refresh();
        }

        public void SetSelectedLine(string doctype, string docno,int lineno)
        {
            if (string.IsNullOrEmpty(docno)) return;
            if (OrderLines==null) return;
            if (lineno == 0) return;
            SelectedLine = OrderLines.FirstOrDefault(r => r.DocumentType == doctype && r.Source_Doc_No == docno && r.Source_Line_No == lineno );
            RaisePropertyChanged("SelectedLine");
        }

        public void Refresh()
        {
            var tempSelected = SelectedLine;
            var tempSelectedDetail = SelectedDetail;
            IsLoading = true;
            SelectedLine = null;
            SelectedDetail = null;
            Obj = new WareHousePickListBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjPicked = new WareHouseItemPickBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            OrderLines = new ObservableCollection<WS_WH_Pick_List>();
            PickedLines = new ObservableCollection<WS_WH_ItemPick>();
            RaisePropertyChanged("ProductTrayWeightLines");
            EnableCard = false;
            BindOrderGrid();
            if (tempSelected != null)
            {
                SelectedLine = OrderLines.SingleOrDefault(r => r.DocumentType == tempSelected.DocumentType && r.Source_Doc_No == tempSelected.Source_Doc_No && r.Source_Line_No == tempSelected.Source_Line_No && r.Pick_List_Entry_No == tempSelected.Pick_List_Entry_No);
            }
            else
            {
                if (OrderLines != null)
                {
                    SelectedLine = OrderLines.FirstOrDefault();
                } 
            }
            SetViewLoad();
            if (tempSelectedDetail != null)
            {
                SelectedDetail = PickedLines.SingleOrDefault(r => r.Pick_List_Entry_No == tempSelectedDetail.Pick_List_Entry_No && r.PL_Detail_Line_No == tempSelectedDetail.PL_Detail_Line_No);
            }
            else
            { 
                if (PickedLines != null)
                {
                    SelectedDetail = PickedLines.LastOrDefault();
                }
            }
            RaisePropertyChanged("SelectedLine");
            var tmpSearch = SearchText;
            SearchText = "";
            SearchText = tmpSearch;
            IsLoading = false;
        }

        public void SearchItem(string option, string searchtext)
        {
            try
            {
                if (SelectedLine == null) throw new Exception("Order not selected.");
                WS_ItemPickInsert row = new WS_ItemPickInsert();
                if (option == "Full Carton")
                {
                    row.Carton_No = searchtext;
                }
                else if (option == "Partial Carton")
                {
                    row.Partial_Carton = true;
                    row.Partial_CartonSpecified = true;
                    row.Carton_No = searchtext;
                }
                else if (option == "Pallet")
                {
                    row.Full_Pallet_Pick = true;
                    row.Full_Pallet_PickSpecified = true;
                    row.Nav_pallet_No = searchtext;
                }
                row.Pick_List_Entry_No = SelectedLine.Pick_List_Entry_No;
                row.Pick_List_Entry_NoSpecified = true;
                WS_WH_Pick_List temp =  (WS_WH_Pick_List) SelectedLine.Clone();
                ItemPickInsertBiz ObjInsert = new ItemPickInsertBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                string msg= ObjInsert.CheckExpiry(temp, row); 
                if (!string.IsNullOrEmpty(msg))
                {
                    if (DXMessageBox.Show(msg, "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    {
                        return;
                    }
                    else
                    {
                        ObjInsert.AddRow(temp, row);
                    }
                }else
                {
                    ObjInsert.AddRow(temp, row);
                }
                SetViewLoad();
            }
            catch (Exception ex)
            {
                if (ex.Message.Equals("Weight request has been submitted. Please refresh data in weighing machine pc."))
                { 
                    GotoUnpack();
                }
                else
                {
                    DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }

        public void GotoUnpack()
        {
            ParentModel.LoadUnpackingScreen(SelectedLine.DocumentType, SelectedLine.Source_Doc_No, SelectedLine.Source_Line_No.ToString(),FromSalesOrder);
        }

        public void Back()
        {
            //string doctype = SelectedLine==null? "": SelectedLine.DocumentType;
            //string docno= SelectedLine == null ? "" : SelectedLine.Source_Doc_No;
            //ParentModel.LoadSalesOrderScreen(doctype, docno);
            ParentModel.LoadSalesOrderScreen(DocType, DocNo);
        }
        private void SetViewLoad()
        {
            try
            {
                if (SelectedLine != null)
                {
                    BindProductTrayGrid();
                    EnableCard = true;
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        private bool enablecard;

        public bool EnableCard
        {
            get { return enablecard; }
            set
            {
                enablecard = value;
                RaisePropertyChanged("EnableCard");
            }
        }


        public void ExecuteRowSelectedCommand(object row)
        {
            try
            {
                if (row == null) return;
                SelectedLine = (WS_WH_Pick_List)row;
                RaisePropertyChanged("SelectedLine");
                SetViewLoad();
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }


        private void BindProductTrayGrid()
        {
            try
            {
                if (SelectedLine != null)
                {
                    var list = ObjPicked.GetMultiple(SelectedLine.Pick_List_Entry_No);
                    PickedLines = new ObservableCollection<WS_WH_ItemPick>(list);
                    RaisePropertyChanged("PickedLines");
                }
                else
                {
                    PickedLines = null;
                    SelectedDetail = null;
                    RaisePropertyChanged("PickedLines");
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        private WS_WH_ItemPick _selectedDetail;

        public WS_WH_ItemPick SelectedDetail
        {
            get { return _selectedDetail; }
            set
            {
                _selectedDetail = value;
                RaisePropertyChanged("SelectedDetail");
            }
        }


        public void DeleteDetail(WS_WH_ItemPick row)
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to delete?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (PickedLines != null)
                {
                    var item = PickedLines.SingleOrDefault(r => r.PL_Detail_Line_No == row.PL_Detail_Line_No && r.Pick_List_Entry_No == row.Pick_List_Entry_No);
                    if (item.Key != null)
                    {
                        PickedLines.Remove(item);
                        RaisePropertyChanged("PickedLines");
                        ObjPicked.Delete(item);
                    }
                }
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }



        public void Submit()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to submit?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (SelectedLine == null) throw new Exception("Please select a order."); 
                var line = Obj.Get(SelectedLine.DocumentType, SelectedLine.Source_Doc_No, SelectedLine.Source_Line_No,SelectedLine.Pick_List_Entry_No);
                if (line != null)
                {
                    line.Picked = true;
                    line.PickedSpecified = true;
                    Obj.Update(ref line);
                }
                SelectedLine = null;
                SelectedDetail = null;
                if (ShowBackButton)
                {
                    if (OrderLines.Count > 1)
                    {
                        Refresh();
                    }
                    else {
                        Back();
                    } 
                }
                else
                {
                    Refresh();
                }
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsLoading = false;
        }


        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        [ServiceProperty(Key = "NewLineDialogService")]
        protected virtual IDialogService NewLineDialogService { get { return null; } }

        public void CreateNew()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to create new line?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                ShowrNewLinForm();
                //IsLoading = true; 
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            //IsLoading = false;
        }

        public void Delete()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to delete?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                //if (!SelectedLine.User_Created) throw new Exception("Unable to delete the system record.");
                var rowDelete = Obj.Get(SelectedLine.Pick_List_Entry_No);
                Obj.Delete(rowDelete);
                SelectedLine = null;
                Refresh();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void ShowrNewLinForm()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            PickingNewLineModel vm = new PickingNewLineModel("", "");
            NewLineDialogService.ShowDialog(null, title: string.Format("Create New Line. {0}/{1}", SelectedLine.Source_Doc_No, SelectedLine.Source_Line_No), viewModel: vm);
            App.Current.MainWindow.Effect = null;
            if (vm.IsSave)
            {
                IsLoading = true;
                WS_WH_Pick_List rownew = SelectedLine;
                rownew.Key = null;
                rownew.Pick_List_Entry_No = 0;
                rownew.Pick_List_Entry_NoSpecified = true;
                rownew.Lot_No = vm.LotNo;
                rownew.Wh_Lane_No = vm.LaneNo;
                Obj.Add(ref rownew);
                Refresh();
            }
            System.GC.Collect();
        }

        public void ShowUpdateLineForm(WS_WH_Pick_List line)
        {
            try
            {
                return;
                //if (line == null) return;
                //if (PickedLines.Count > 0) throw new Exception("Not allowed to update lot or lane no.");
                //App.Current.MainWindow.Effect = new BlurEffect();
                //PickingNewLineModel vm = new PickingNewLineModel(line.Lot_No, line.Wh_Lane_No);
                //NewLineDialogService.ShowDialog(null, title: string.Format("Update Lot and Lane No.  {0}/{1}", SelectedLine.Source_Doc_No, SelectedLine.Source_Line_No), viewModel: vm);
                //App.Current.MainWindow.Effect = null;
                //if (vm.IsSave)
                //{
                //    IsLoading = true;
                //    var rowUpdate = Obj.Get(SelectedLine.Pick_List_Entry_No);
                //    rowUpdate.Lot_No = vm.LotNo;
                //    rowUpdate.Wh_Lane_No = vm.LaneNo;
                //    Obj.Update(ref rowUpdate);
                //    Refresh();
                //}
                //System.GC.Collect();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsLoading = false;
        }

        [ServiceProperty(Key = "RemarksDialogService")]
        protected virtual IDialogService RemarksDialogService { get { return null; } }


        public void ShowrRemarksForm()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            RemarksViewModel vm = new RemarksViewModel(SelectedLine.Remarks);
            RemarksDialogService.ShowDialog(null, title: "Remarks", viewModel: vm);
            App.Current.MainWindow.Effect = null;
            System.GC.Collect();
        }


        private void PrintCustomer()
        {
            try
            {
                if (SelectedLine == null) return;
                if (DXMessageBox.Show("Are you sure want to print?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                xrCustomer report = new xrCustomer();
                report.ShowPrintMarginsWarning = false;
                dsCustomer ds = new dsCustomer();
                dsCustomer.dtCustomerRow row = (dsCustomer.dtCustomerRow)ds.dtCustomer.NewRow();
                row.CustomerType = SelectedLine.CustomerType;
                row.CustomerName = SelectedLine.CustName;
                row.AddressLine1 = SelectedLine.CustAddr;
                row.PostalCode = SelectedLine.CustPostalCode;
                row.DeliveryZone = SelectedLine.CustZone;
                row.ExtDocumentNo = SelectedLine.ExtDocNo;
                row.SalesOrderNo = SelectedLine.SONo;
                ds.dtCustomer.Rows.Add(row);
                report.DataSource = ds;
                ReportPrintTool tool = new ReportPrintTool(report);
                tool.AutoShowParametersPanel = false; 
                tool.Print(Global.PrinterName);
                //tool.ShowPreviewDialog();
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

        public void PrintTotalLabel()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to print the total?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                if (SelectedLine == null) return;
                IsLoading = true;
                XtraReport report = new XtraReport();
                report = new xrPickingTotal(); 
                report.ShowPrintMarginsWarning = false;
                dsTrayLabel ds = new dsTrayLabel();
                dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
                row.ItemCode = SelectedLine.Item_No;
                row.ItemDescription = SelectedLine.Item_Description;
                row.BatchOrLotNo = SelectedLine.Lot_No;
                row.Ingredients = "";
                //hide as per request on 26/01/2021 start
                row.Company = ""; //row.Company = SelectedLine.CompanyName;
                //hide as per request on 26/01/2021 end
                row.ShowBalance = false;
                row.SizeAndPackaging = string.Format("{0}/{1}", SelectedLine.Source_Doc_No,SelectedLine.Source_Line_No); 
                row.BestBefore= string.Format("{0:dd.MM.yyyy}", SelectedLine.Shipment_Date); 
                //row.Ingredients = SelectedLine.Ingredients;  
                //row.ProductionDate = string.Format("{0:dd.MM.yyyy}", DateTime.Now.Date);
                //row.BestBefore = string.Format("{0:dd.MM.yyyy}", ExpiryDate);
                //row.StoreTemperature = SelectedLine.StoreTemp;
                //row.SizeAndPackaging = SelectedLine.PackagingSize;
                row.TotalPcs = PickedLines.Where(r => r.Key != null).Count().ToString();
                decimal totalwt = PickedLines.Sum(r => r.Qty_Picked);
                row.Weight = string.Format("{0:#0.000} {1}", totalwt, SelectedLine.ItemUOM);
                row.ItemMode = "Weight";
                row.BarcodeNo = row.SizeAndPackaging;
                //row.HalalLogo = SelectedLine.HalalLogo;
                row.ShowCartonNo = true;
               // row.CartonNo = SelectedCarton.CartonNo;
                ds.dtTrayLabel.Rows.Add(row);
                report.DataSource = ds;
                ReportPrintTool tool = new ReportPrintTool(report);
                tool.AutoShowParametersPanel = false;
                //tool.ShowRibbonPreviewDialog();
                tool.Print(Global.PrinterName); 
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

        private void PrintCartonLabel(WS_WH_ItemPick SelectedCarton)
        {
            try
            { 
                if (DXMessageBox.Show("Are you sure want to print?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                var rowPicked = ObjPickedCarton.Get(SelectedCarton.Pick_List_Entry_No, SelectedCarton.PL_Detail_Line_No);
                if (rowPicked == null) return;

                IsLoading = true;
                XtraReport report = new XtraReport();
                report = new xrPickingCartonLabel_Format1();
                ////if (SelectedLine.LabelFormat.Equals("Format2"))
                ////{
                ////    report = new xrCartonLabel_Format2();
                ////}
                report.ShowPrintMarginsWarning = false;
                dsTrayLabel ds = new dsTrayLabel();
                dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
                row.ItemCode = rowPicked.Item_No;
                row.ItemDescription = rowPicked.ItemDesc;
                row.BatchOrLotNo = rowPicked.Lot_No;
                row.Ingredients = "";
                row.ShowBalance = false; 
                //hide as per request on 26/01/2021 start
                row.Company = ""; //row.Company = rowPicked.CompanyName;
                //hide as per request on 26/01/2021 end
                //row.Ingredients = SelectedLine.Ingredients;  
                row.ProductionDate = string.Format("{0:dd.MM.yyyy}", rowPicked.ProdDate);
                row.BestBefore = string.Format("{0:dd.MM.yyyy}", rowPicked.ExpDate);
                row.StoreTemperature = rowPicked.StorageTemp;
                row.SizeAndPackaging = rowPicked.SizeNPakaging; 
                row.Weight = string.Format("{0:#0.000} {1}", rowPicked.Qty_Picked, SelectedLine.ItemUOM);
                row.ItemMode = "Weight";
                row.BarcodeNo = rowPicked.Carton_No;
                row.CartonNo = rowPicked.Carton_No;
                if (rowPicked.Full_Pallet_Pick) {
                    row.BarcodeNo = rowPicked.Nav_pallet_No;
                    row.CartonNo = rowPicked.Nav_pallet_No;
                    row.ProductionDate = "";
                    row.BestBefore = "";
                }
                row.HalalLogo = rowPicked.HalalLogo;
                row.ShowCartonNo = true; 
                ds.dtTrayLabel.Rows.Add(row);
                report.DataSource = ds;
                ReportPrintTool tool = new ReportPrintTool(report);
                tool.AutoShowParametersPanel = false;
                //tool.ShowRibbonPreviewDialog(); 
                tool.Print(Global.PrinterName); 
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }
    }
}