using System;
using DevExpress.Mvvm;
using System.Collections.ObjectModel;
using AsteriskSnorrefood.Service;
using System.Windows.Input;
using DevExpress.Xpf.Core;
using System.Linq;
using netoaster;
using System.IO.Ports;
using System.Threading;
using System.Text.RegularExpressions;
using System.Windows;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using DevExpress.XtraReports.UI;
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using DevExpress.Mvvm.DataAnnotations;
using AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service;
using System.Windows.Media.Effects;

namespace AsteriskSnorreFood.ViewModels
{
    public class RawMaterialViewModel : BaseModel
    {
        private SerialPort serialPort { get; set; }
        public ObservableCollection<WS_Fresh_Item> OrderLines { get; set; }
        public ObservableCollection<WS_Fresh_Item> OrderLinesDetails { get; set; }

        public ObservableCollection<WS_Product_Tray_Weight> ProductTrayWeightLines { get; set; }

        public WS_Fresh_Item SelectedLine { get; set; }
        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        public ICommand PrintCustomerLabelCommand { get; private set; }

        private FreshItemBiz ObjFreshItemBiz { get; set; }
        private ProductTrayWeightBiz ObjProductTrayWeightBiz { get; set; }
        private CodeUnitBiz ObjCU { get; set; }


        public RawMaterialViewModel()
        {
            ExpiryDate = DateTime.Now.Date.AddDays(Global.RawMaterialBestBefore);
            RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            DeleteDetailCommand = new DelegateCommand<int>(DeleteDetail);
            PrintCustomerLabelCommand = new DelegateCommand(PrintCustomer);

            ObjFreshItemBiz = new FreshItemBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjCU = new CodeUnitBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            OrderLines = new ObservableCollection<WS_Fresh_Item>();
            OrderLinesDetails = new ObservableCollection<WS_Fresh_Item>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            //BindOrderGrid();
            //SetViewLoad();
        }

        private void BindOrderGrid()
        {
            try
            {
                var orders = ObjFreshItemBiz.GetAllRMItem();
                OrderLines = new ObservableCollection<WS_Fresh_Item>();
                foreach (var item in orders)
                    OrderLines.Add(item);
                SelectedLine = orders.FirstOrDefault();
                RaisePropertyChanged("OrderLines");
                //RaisePropertyChanged("SelectedLine");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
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
                else {
                    ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
                    OrderLinesDetails = new ObservableCollection<WS_Fresh_Item>();
                    RaisePropertyChanged("OrderLinesDetails");
                    RaisePropertyChanged("ProductTrayWeightLines");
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

        public void SetSerialPort()
        {
            //try
            //{
                serialPort = new SerialPort(Global.SerialPortName);
                //transfer mode
                //serialPort.BaudRate = 2400;
                //serialPort.DataBits = 7;

                //read mode
                serialPort.BaudRate = 9600;
                serialPort.DataBits = 8;

                serialPort.Parity = Parity.None;
                serialPort.Handshake = Handshake.None;
                serialPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(Recieve);
                serialPort.Open();
                //print mode
                //this.serialPort.Write("XD12 1\r\n");
                //this.serialPort.ReadExisting();
                Global.CurrentPort = serialPort;
            //}
            //catch (Exception ex)
            //{
            //    //DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            //    ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            //}
        }


        public void OnManualEnterWeight(bool print)
        {
            if (SelectedDetail.Weight <= 0) return;
            SelectedDetail.WeightSpecified = true;
            SelectedDetail.Date_Weight = DateTime.Now.Date;
            SelectedDetail.Date_WeightSpecified = true;
            SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
            SelectedDetail.Time_WeightSpecified = true;
            SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
            SelectedDetail.Expiry_DateSpecified = true;
            SelectedDetail.Production_Date = DateTime.Now.Date;
            SelectedDetail.Production_DateSpecified = true;
            SelectedDetail.No_of_Fish_RequiredSpecified = true;
            UpdateCurrentDetail();
            var lstEmptyRow = ProductTrayWeightLines.Where(r => r.Weight <= 0);
            if (lstEmptyRow.Count() > 0)
            {
                MoveNextLine();
            }
            else
            {
                AddProductTrayWeightNewLine();
            }
        }

        private void UpdateCurrentDetail()
        {
            if (SelectedDetail.Key != null)
            {
                var temp_tray = SelectedDetail;
                ObjProductTrayWeightBiz.Update(ref temp_tray);
                SelectedDetail = temp_tray;
                var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == SelectedDetail.Tray_No);
                var index = ProductTrayWeightLines.IndexOf(item);
                ProductTrayWeightLines[index] = SelectedDetail;
            }
        }

        private void Recieve(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                string data;
                Thread.Sleep(600);
                data = this.serialPort.ReadExisting();
                string[] lines = data.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                bool dataUpdate = false;
                if (lines.Count() >= 3)
                {
                    //data = lines[2].Replace("Gross", "").Replace(" ", "").Replace("Kg", "");
                    //data = Regex.Replace(data, "[^0-9.]", "");
                    //dataUpdate = true;
                    data = lines[2].Replace("Gross", "").Replace(" ", "").Replace("Kg", "");
                    if (lines.Count() >= 5)
                    {
                        data = lines[4].Replace("Net", "").Replace(" ", "").Replace("Kg", "");
                    }
                    data = Regex.Replace(data, "[^0-9.]", "");
                    dataUpdate = true;
                }
                if (dataUpdate)
                {
                    if (SelectedLine != null && SelectedDetail != null)
                    {
                        if (Convert.ToDecimal(data) <= 0) return;
                        SelectedDetail.Weight = Convert.ToDecimal(data);
                        SelectedDetail.WeightSpecified = true;
                        SelectedDetail.Date_Weight = DateTime.Now.Date;
                        SelectedDetail.Date_WeightSpecified = true;
                        SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                        SelectedDetail.Time_WeightSpecified = true;
                        SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;

                        SelectedDetail.Expiry_Date = ExpiryDate;
                        SelectedDetail.Expiry_DateSpecified = true;
                        SelectedDetail.Production_Date = DateTime.Now.Date;
                        SelectedDetail.Production_DateSpecified = true;
                        //SelectedDetail.No_of_Fish_Required = 1;
                        SelectedDetail.No_of_Fish_RequiredSpecified = true;
                        //Console.Beep(1000, 500);
                        //var o = new int[]{ SelectedDetail.Tray_No,0};  
                        //Thread.Sleep(1000);
                        if (SelectedDetail.Key != null)
                        {
                            OnManualEnterWeight(true);
                        }
                        else
                        {
                            AddProductTrayWeightNewLine();
                        }
                        //Console.Beep(1000, 500); 
                    }
                }
                lines = null;
                data = null;
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        public void ExecuteRowSelectedCommand(object row)
        {
            try
            {
                if (row == null) return;
                SelectedLine = (WS_Fresh_Item)row;
                RaisePropertyChanged("SelectedLine");
                SetViewLoad();
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }


        public void Refresh()
        {
            var tempSelectedLine = SelectedLine;
            var tempSelectedDetail = SelectedDetail;
            IsLoading = true;
            SelectedLine = null;
            SelectedDetail = null;
            ObjFreshItemBiz = new FreshItemBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            OrderLinesDetails = new ObservableCollection<WS_Fresh_Item>();
            EnableCard = false;
            BindOrderGrid();
            if (tempSelectedLine != null)
            {
                SelectedLine = OrderLines.SingleOrDefault(r => r.Document_Type == tempSelectedLine.Document_Type && r.Document_No == tempSelectedLine.Document_No && r.Line_No == tempSelectedLine.Line_No);
            }
            else
            {
                if (OrderLines != null)
                {
                    SelectedLine = OrderLines.LastOrDefault();
                } 
            }
            RaisePropertyChanged("SelectedLine");
            SetViewLoad(); 
            if (tempSelectedDetail != null)
            {
                if (tempSelectedDetail.Key != null)
                    SelectedDetail = ProductTrayWeightLines.SingleOrDefault(r => r.Document_Type == tempSelectedDetail.Document_Type && r.Document_No == tempSelectedDetail.Document_No && r.Document_Line_No == tempSelectedDetail.Document_Line_No && r.Detail_Line_No == tempSelectedDetail.Detail_Line_No && r.Tray_No == tempSelectedDetail.Tray_No);
            }
            else
            {
                if (ProductTrayWeightLines != null)
                {
                    SelectedDetail = ProductTrayWeightLines.LastOrDefault();
                } 
            }  
            IsLoading = false;
            var tmpSearch = SearchText;
            SearchText = "";
            SearchText = tmpSearch;
        }

        private void BindProductTrayGrid()
        {
            IsLoading = true;
            try
            {
                if (SelectedLine != null)
                {
                    var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple("SO", SelectedLine.Document_No, SelectedLine.Line_No, 1);
                    ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>(product_weight_lines);
                    SelectedDetail = ProductTrayWeightLines.LastOrDefault();
                    if (SelectedDetail != null)
                    {
                        if (!string.IsNullOrEmpty(SelectedDetail.Source_PO_No))
                        {
                            SelectedLedger = new WS_Item_Ledger_Entry()
                            {
                                SourceTableID = SelectedDetail.Source_Table_ID,
                                Source_No = SelectedDetail.Vendor_No,
                                VendorName = SelectedDetail.Vendor_Name,
                                Item_No = SelectedDetail.Source_Item_No,
                                Posting_Date = SelectedDetail.Receipt_Date,
                                PO_No = SelectedDetail.Source_PO_No
                            };
                        }
                    }
                    if (SelectedLine.Portion_Order_inital_WO_No == 0)
                    {
                        var order_lines = new List<WS_Fresh_Item>();
                        order_lines.Add(SelectedLine);
                        OrderLinesDetails = new ObservableCollection<WS_Fresh_Item>(order_lines);
                    }
                    else
                    {
                        var order_lines = ObjFreshItemBiz.GetAllRMDetail(SelectedLine.Portion_Order_inital_WO_No, SelectedLine.Shipment_Date);
                        OrderLinesDetails = new ObservableCollection<WS_Fresh_Item>(order_lines);
                    }

                    RaisePropertyChanged("OrderLinesDetails");
                    AddProductTrayWeightNewLine();
                }
                else
                {
                    ProductTrayWeightLines = null;
                    SelectedDetail = null;
                    RaisePropertyChanged("ProductTrayWeightLines");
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
      
        private WS_Product_Tray_Weight _selectedDetail;
        public WS_Product_Tray_Weight SelectedDetail
        {
            get { return _selectedDetail; }
            set
            {
                _selectedDetail = value;
                RaisePropertyChanged("SelectedDetail");
            }
        }



        public void AddProductTrayWeightNewLine()
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    var row_insert = ProductTrayWeightLines.OrderByDescending(r => r.Tray_No).FirstOrDefault();
                    if (row_insert != null)
                    {
                        if (row_insert.Key == null)
                        {
                            ObjProductTrayWeightBiz.Insert(ref row_insert);
                            var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == row_insert.Tray_No);
                            var index = ProductTrayWeightLines.IndexOf(item);
                            ProductTrayWeightLines[index] = row_insert;
                        }
                    }

                    var line_no = ProductTrayWeightLines.Count == 0 ? 0 : ProductTrayWeightLines.Max(r => r.Tray_No);
                    WS_Product_Tray_Weight row_new = new WS_Product_Tray_Weight()
                    {
                        Date_Weight = DateTime.Now.Date,
                        Date_WeightSpecified = true,
                        Detail_Line_No = 1,
                        Detail_Line_NoSpecified = true,
                        Tray_No = line_no + 1,
                        Tray_NoSpecified = true,
                        Document_Line_No = Convert.ToInt32(SelectedLine.Line_No),
                        Document_Line_NoSpecified = true,
                        Document_No = SelectedLine.Document_No,
                        Document_Type = (AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type), "SO"),
                        Document_TypeSpecified = true,
                        Processing_Required = false,
                        Weight_UOM = SelectedLine.Weight_UOM,
                        Expiry_Date = ExpiryDate,
                        Expiry_DateSpecified = true,
                        Processing_RequiredSpecified = true,
                        No_of_Fish_Required = 1,
                        No_of_Fish_RequiredSpecified = true
                    };
                    SetLedgerDetail(row_new);
                    ProductTrayWeightLines.Add(row_new);
                    RaisePropertyChanged("ProductTrayWeightLines");
                    Thread.Sleep(1000);
                    SelectedDetail = ProductTrayWeightLines.LastOrDefault();
                    RaisePropertyChanged("SelectedDetail");
                });
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        public void DeleteDetail(int LineNo)
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to delete?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (ProductTrayWeightLines != null)
                {
                    var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == LineNo);
                    if (item.Key != null)
                    {
                        ProductTrayWeightLines.Remove(item);
                        RaisePropertyChanged("ProductTrayWeightLines");
                        ObjProductTrayWeightBiz.Delete(item);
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

        private void PrintCustomer()
        {
            if (DXMessageBox.Show("Are you sure want to print?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
            xrCustomer report = new xrCustomer();
            report.ShowPrintMarginsWarning = false;
            dsCustomer ds = new dsCustomer();
            dsCustomer.dtCustomerRow row = (dsCustomer.dtCustomerRow)ds.dtCustomer.NewRow();
            row.CustomerType = SelectedLine.CustomerType;
            row.CustomerName = SelectedLine.CustName;
            row.AddressLine1 = SelectedLine.CustAddr;
            row.PostalCode = SelectedLine.CustPostalCode;
            row.DeliveryZone = SelectedLine.CustZone;
            ds.dtCustomer.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog();
            tool.Print(Global.PrinterName);
        }

        public void Save()
        {

            try
            {
                if (DXMessageBox.Show("Are you sure want to submit?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }

                int line_no = 0;
                foreach (var line in ProductTrayWeightLines)
                { 
                    if (SelectedLine.ItemManagementMode == "Qty")
                    {
                        if (line.No_of_Fish_Required % 1 != 0)
                        {
                            throw new Exception(string.Format("Invalid Qty entered at line no {0}", line_no));
                        }
                    }
                }

                IsLoading = true;
                if (SelectedLine == null) throw new Exception("Please select a order.");
                decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                decimal noOfFish = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);
                PrintCartonLabel(total_wt, noOfFish);

            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

        public void PrintCartonLabel(decimal total_wt, decimal no_of_fishes)
        {
            xrRawMaterial report = new xrRawMaterial();
            report.ShowPrintMarginsWarning = false;
            dsTrayLabel ds = new dsTrayLabel();
            dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
            row.ItemCode = SelectedLine.RM_Item_Code;
            row.ItemDescription = SelectedLine.RmDescription;
            //row.ItemDescription = SelectedLine.Description;
            row.BatchOrLotNo = "";
            //var orders=OrderLinesDetails.Select(r=>r.)
            string order_desc = "";
            row.ShowBalance = false;
            foreach (var item in OrderLinesDetails)
            {
                order_desc = order_desc + (!string.IsNullOrEmpty(order_desc) ? ", " : "") + string.Format("{0}/{1}/{2}{3}", item.Document_No, item.Line_No, item.Order_Quantity, item.Weight_UOM);
            }
            row.Ingredients = order_desc;
            row.ProductionDate = string.Format("{0:dd.MM.yyyy}", DateTime.Now.Date);
            row.BestBefore = string.Format("{0:dd.MM.yyyy}", SelectedLine.Shipment_Date);
            row.StoreTemperature = SelectedLine.StoreTemp;
            row.TotalPcs = no_of_fishes.ToString();
            row.Weight = string.Format("{0:#0.000} {1}", total_wt, SelectedLine.Weight_UOM);
            row.BarcodeNo = SelectedLine.RM_Item_Code;
            row.HalalLogo = false;
            row.SizeAndPackaging = "";
            row.ShowCartonNo = false;
            //row.HalalLogo = SelectedLine.HalalLogo;
            ds.dtTrayLabel.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog(); 
            for (int i = 0; i < Global.RawMaterialCartonLabelCopies; i++)
            {
                tool.Print(Global.PrinterName);
            } 
           
            ObjCU.UpdateSOWeight("SO", SelectedLine.Document_No, SelectedLine.Line_No, total_wt, no_of_fishes, ExpiryDate);
            SuccessToaster.Toast(this.ParentModel.View, "Success", "Data has been updated successfully.", position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            SelectedLine = null;
            SelectedDetail = null;
            Refresh();
        }

        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        public decimal GetNoOfFish()
        {
            if (ProductTrayWeightLines == null) return 0;
            decimal noOfFish = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);
            return noOfFish;
        }

        private void MoveNextLine()
        {
            var index = ProductTrayWeightLines.IndexOf(SelectedDetail);
            if (ProductTrayWeightLines.ElementAtOrDefault(index + 1) != null)
            {
                SelectedDetail = ProductTrayWeightLines[index + 1];
                if (SelectedDetail.Weight > 0) MoveNextLine();
            }
        }


        [ServiceProperty(Key = "ItemLedgerDialogService")]
        protected virtual IDialogService ItemLedgerDialogService { get { return null; } }
        public WS_Item_Ledger_Entry SelectedLedger { get; set; }
        public void OpenLedger()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            LookupItemBalanceModel vm = new LookupItemBalanceModel(SelectedLine.RM_Item_Code);
            ItemLedgerDialogService.ShowDialog(null, title: "Item Ledger", viewModel: vm);
            App.Current.MainWindow.Effect = null;
            if (vm.SelectedDetail != null)
            {
                SelectedLedger = vm.SelectedDetail;
                SetLedgerDetail(SelectedDetail);
                UpdateCurrentDetail();
            }
        }

        private void SetLedgerDetail(WS_Product_Tray_Weight row)
        {
            if (SelectedLedger == null) return;
            row.SourcePO = SelectedLedger.PO_No;
            row.Source_Item_No = SelectedLine.RM_Item_Code;
            row.Source_Table_ID = SelectedLedger.SourceTableID;
            row.Source_Table_IDSpecified = true;
            row.Receipt_Date = SelectedLedger.Posting_Date;
            row.Vendor_No = SelectedLedger.Source_No;
            row.Vendor_Name = SelectedLedger.VendorName;
        }

    }
}