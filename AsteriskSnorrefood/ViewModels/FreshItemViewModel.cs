using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service;
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Xpf.Core;
using DevExpress.XtraReports.UI;
using netoaster;
using System;
using System.Collections.Generic;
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
    public class FreshItemViewModel : BaseModel
    {
        private SerialPort serialPort { get; set; }
        public ObservableCollection<WS_Fresh_Item> OrderLines { get; set; }
        public ObservableCollection<WS_Product_Tray_Weight> ProductTrayWeightLines { get; set; }
        public List<WS_WH_Pick_List> PickList { get; set; }

        public WS_Fresh_Item SelectedLine { get; set; }
        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        public ICommand PrintCustomerLabelCommand { get; private set; }
        public ICommand PrintLabelCommand { get; private set; }

        private FreshItemBiz ObjFreshItemBiz { get; set; }
        private ProductTrayWeightBiz ObjProductTrayWeightBiz { get; set; }
        private CodeUnitBiz ObjCU { get; set; }
        private WareHousePickListBiz ObjWOPick { get; set; }
        private TransferHeaderBiz ObjXferHeader { get; set; }

        private TransferLineBiz ObjXferLines { get; set; }


        public bool ProcessingRequired { get; set; }
        public bool IsDirectDelivery { get; set; }


        public string DocNo { get; set; }
        public string DocType { get; set; }
        public string LineNo { get; set; }
        public string ProductClassification { get; set; }

        public FreshItemViewModel()
        {
            ProductClassification = "Frozen";
            if (Global.CurrentStation == ProductionStage.FreshItem)
            {
                ProcessingRequired = true;
                ExpiryDate = DateTime.Now.Date.AddDays(Global.FreshItemBestBefore);
            }
            else
            {
                ExpiryDate = DateTime.Now.Date.AddDays(Global.DirectDeliveryBestBefore);
                IsDirectDelivery = true;
            }
            RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            DeleteDetailCommand = new DelegateCommand<int>(DeleteDetail);
            PrintCustomerLabelCommand = new DelegateCommand(PrintCustomer);
            PrintLabelCommand = new DelegateCommand<object>(PrintLabel);
            ObjFreshItemBiz = new FreshItemBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjCU = new CodeUnitBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjWOPick = new WareHousePickListBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            ObjXferHeader = new TransferHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjXferLines = new TransferLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            OrderLines = new ObservableCollection<WS_Fresh_Item>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            PickList = new List<WS_WH_Pick_List>();
            //BindOrderGrid();
            //SetViewLoad();
        }

        public void Back()
        {
            serialPort.Close();
            ParentModel.LoadSalesOrderScreen(DocType, DocNo);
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

        public void ResetFilter(bool processing_rqd, string doctype, string docno, string line_no, string classification)
        {
            ShowBackButton = true;
            DocNo = docno;
            DocType = doctype;
            LineNo = line_no;
            ProductClassification = classification;
            if (processing_rqd)
            {
                ProcessingRequired = true;
                ExpiryDate = DateTime.Now.Date.AddDays(Global.FreshItemBestBefore);
            }
            else
            {
                ExpiryDate = DateTime.Now.Date.AddDays(Global.DirectDeliveryBestBefore);
                IsDirectDelivery = true;
            }
            Refresh();
        }


        private void BindOrderGrid()
        {
            try
            {
                List<WS_Fresh_Item> orders = new List<WS_Fresh_Item>();
                OrderLines = new ObservableCollection<WS_Fresh_Item>();
                //ProductClassification = ProductClassification ?? "";
                if (!ProductClassification.Equals("Fresh"))
                {
                    if (ShowBackButton)
                    {
                        orders = ObjFreshItemBiz.GetAllFreshItem(ProcessingRequired, DocNo).OrderBy(r => r.Shipment_Date).ThenBy(n => n.Document_No).ToList();
                    }
                    else
                    {
                        orders = ObjFreshItemBiz.GetAllFreshItem(ProcessingRequired).OrderBy(r => r.Shipment_Date).ThenBy(n => n.Document_No).ToList();
                    }
                    foreach (var item in orders)
                    {
                        OrderLines.Add(item);
                    }
                }
                else
                {
                    if (DocType == "XO")
                    {
                        var header = ObjXferHeader.Get(DocNo);
                        var XferLines = ObjXferLines.GetAllFresh(DocNo);
                        foreach (var item in XferLines)
                        {
                            string OrderNoWithOrderQty = string.Format("{0}/{1}/{2}/{3}{4}", header.Transfer_to_Name, item.Document_No, item.Line_No, item.Quantity, item.Unit_of_Measure);
                            WS_Fresh_Item row = new WS_Fresh_Item()
                            {
                                Shipment_Date = header.Shipment_Date,
                                OrderNoWithOrderQty = OrderNoWithOrderQty,
                                No = item.Item_No,
                                Description = item.Description,
                                Document_No = item.Document_No,
                                Line_No = item.Line_No,
                                LabelFormat = "Format1",
                                ItemManagementMode=item.ItemManagementMode
                            };
                            OrderLines.Add(row);
                        }

                    }
                    else
                    {
                        PickList = ObjWOPick.GetWorkOrdersByDocNoLineNo(DocNo, LineNo);
                        foreach (var list in PickList)
                        {
                            string OrderNoWithOrderQty = string.Format("{0}/{1}/{2}/{3}{4}", list.CustName, list.Source_Doc_No, list.Source_Line_No, list.Qty_to_Pick, list.ItemUOM);
                            WS_Fresh_Item row = new WS_Fresh_Item()
                            {
                                Shipment_Date = list.Shipment_Date,
                                OrderNoWithOrderQty = OrderNoWithOrderQty,
                                No = list.Item_No,
                                Description = list.Item_Description,
                                Document_No = list.Source_Doc_No,
                                Line_No = list.Source_Line_No,
                                LabelFormat = "Format1",
                                ItemManagementMode=list.ItemManagementMode
                            };
                            OrderLines.Add(row);
                        }
                    }

                }
                SelectedLine = orders.FirstOrDefault();
                RaisePropertyChanged("OrderLines");
                RaisePropertyChanged("SelectedLine");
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
            var o = new int[] { SelectedDetail.Tray_No, 0 };
            if (print)
            {
                if (IsDirectDelivery)
                {
                    PrintLabel(o);
                }
            }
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
                        //SelectedDetail.Weight = SelectedDetail.Weight - SelectedLine.TareWeight;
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
                        Thread.Sleep(1000);
                        var o = new int[] { SelectedDetail.Tray_No, 0 };
                        if (SelectedDetail.Key != null)
                        {
                            OnManualEnterWeight(true);
                        }
                        else
                        {
                            if (IsDirectDelivery)
                            {
                                PrintLabel(o);
                            }
                            AddProductTrayWeightNewLine();
                        }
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
            ObjCU = new CodeUnitBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            OrderLines = new ObservableCollection<WS_Fresh_Item>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            RaisePropertyChanged("ProductTrayWeightLines");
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
                    SelectedLine = OrderLines.FirstOrDefault();
                }
            }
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
            RaisePropertyChanged("SelectedLine");
        }

        private void BindProductTrayGrid()
        {
            try
            {
                if (SelectedLine != null)
                {
                    string doctype = !ProductClassification.Equals("Fresh") ? "SO" : (DocType == "XO" ? DocType : "WORM");
                    var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple(doctype, SelectedLine.Document_No, SelectedLine.Line_No, 1);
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
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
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
                        Document_Type = (AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type), (DocType ?? "SO")),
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
                    //Thread.Sleep(1000);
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
            row.SalesOrderNo = SelectedLine.Document_No;
            ds.dtCustomer.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog();
            tool.Print(Global.PrinterName);
            IsLoading = false;
        }

        public decimal GetNoOfFish()
        {
            if (ProductTrayWeightLines == null) return 0;
            decimal noOfFish = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);
            return noOfFish;
        }

        public void Save()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to submit?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (SelectedLine == null) throw new Exception("Please select a order.");
                int line_no = 0;
                foreach (var line in ProductTrayWeightLines)
                {
                    line_no++;
                    if (string.IsNullOrEmpty(line.SourcePO) && line.Weight!=0)
                    {
                        throw new Exception(string.Format("PO number is required at line no {0}", line_no));
                    }
                    if (string.IsNullOrWhiteSpace(line.SourcePO) && line.Weight != 0)
                    {
                        throw new Exception(string.Format("PO number is required at line no {0}", line_no));
                    }
                    if(SelectedLine.ItemManagementMode== "Qty")
                    {
                        if (line.No_of_Fish_Required % 1 != 0)
                        {
                            throw new Exception(string.Format("Invalid Qty entered at line no {0}", line_no));
                        }
                    } 
                } 
                //PrintCartonLabel(total_wt, noOfFish);
                //PrintCartonLabel(); 
                if (!ProductClassification.Equals("Fresh"))
                {
                    decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                    decimal no_of_fishes = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);
                    ObjCU.UpdateSOWeight("SO", SelectedLine.Document_No, SelectedLine.Line_No, total_wt, no_of_fishes, ExpiryDate);
                    SuccessToaster.Toast(this.ParentModel.View, "Success", "Data has been updated successfully.", position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
                    SelectedLine = null;
                    SelectedDetail = null;
                    if (ShowBackButton)
                    {
                        if (OrderLines.Count > 1)
                        {
                            Refresh();
                        }
                        else
                        {
                            Back();
                        }
                    }
                    else
                    {
                        Refresh();
                    }
                }
                else
                {
                    
                    if (DocType == "XO")
                    {
                        decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                        decimal no_of_fishes = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);
                        ObjCU.UpdateSOWeight("XO", SelectedLine.Document_No, SelectedLine.Line_No, total_wt, no_of_fishes, ExpiryDate);
                        SuccessToaster.Toast(this.ParentModel.View, "Success", "Data has been updated successfully.", position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
                        SelectedLine = null;
                        SelectedDetail = null;
                        if (ShowBackButton)
                        {
                            if (OrderLines.Count > 1)
                            {
                                Refresh();
                            }
                            else
                            {
                                Back();
                            }
                        }
                        else
                        {
                            Refresh();
                        }
                    }
                    else
                    { 
                        WareHouseItemPickBiz ObjItemPick = new WareHouseItemPickBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                        WS_WH_Pick_List row_header = PickList.FirstOrDefault();
                        List<WS_WH_ItemPick> lstInsert = new List<WS_WH_ItemPick>();
                        var lstDetete = ObjItemPick.GetMultipleByEntryNo(row_header.Pick_List_Entry_No);
                        foreach (var rowD in lstDetete)
                        {
                            ObjItemPick.Delete(rowD);
                        }
                        foreach (var tray in ProductTrayWeightLines)
                        {
                            if (tray.Key != null)
                            {
                                WS_WH_ItemPick rowPick = new WS_WH_ItemPick();
                                rowPick.Pick_List_Entry_No = row_header.Pick_List_Entry_No;
                                rowPick.Pick_List_Entry_NoSpecified = true;
                                rowPick.Source_Doc_No = row_header.Source_Doc_No;
                                rowPick.Source_Doc_type = (AsteriskSnorrefood.Service.WS_WH_ItemPick_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_WH_ItemPick_Service.Source_Doc_type), row_header.Source_Doc_type.ToString());
                                rowPick.Source_Doc_typeSpecified = true;
                                rowPick.Source_Line_No = row_header.Source_Line_No;
                                rowPick.Source_Line_NoSpecified = true;
                                rowPick.Shipment_Date = row_header.Shipment_Date;
                                rowPick.Shipment_DateSpecified = true;
                                rowPick.Variant_Code = row_header.Variant_Code;
                                rowPick.Reference_PL_Entry_No = row_header.Pick_List_Entry_No;
                                rowPick.Reference_PL_Entry_NoSpecified = true;
                                rowPick.Item_No = row_header.Item_No;
                                rowPick.Document_Lot_No = tray.Source_PO_No;
                                rowPick.Qty_Picked = tray.Weight;
                                rowPick.Qty_PickedSpecified = true;
                                lstInsert.Add(rowPick);
                            }
                        }
                        if (lstInsert.Count > 0)
                        {
                            ObjItemPick.InsertMultiple(ref lstInsert);
                            var rowUpdate = ObjWOPick.Get(row_header.Pick_List_Entry_No);
                            rowUpdate.Picked = true;
                            rowUpdate.PickedSpecified = true;
                            ObjWOPick.Update(ref rowUpdate);
                            Back();
                        }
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

        public void PrintLabel(object parameter)
        {

            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    //IsLoading = true; 
                    var o = (int[])parameter;
                    int tray_no = o[0];
                    int movenext = o[1];
                    var row_selected = ProductTrayWeightLines.Where(r => r.Tray_No == tray_no).FirstOrDefault();
                    //if (!PrinterUtility.CheckPrinterAvailable(Global.PrinterName)) return; 
                    XtraReport report = new XtraReport();
                    report = new xrProductionLine_Format1();
                    if (SelectedLine.LabelFormat.Equals("Format2"))
                    {
                        report = new xrProductionLine_Format2();
                    }
                    report.ShowPrintMarginsWarning = false;
                    dsTrayLabel ds = new dsTrayLabel();
                    dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
                    row.ItemCode = SelectedLine.No;
                    row.ItemDescription = SelectedLine.Description;
                    row.BatchOrLotNo = "";
                    row.Ingredients = "";
                    row.ShowBalance = false;
                    //row.BarcodeNo = Truncate( string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No),12);
                    row.BarcodeNo = SelectedLine.Document_No;
                    //row.BarcodeNo = "W17A0001-P17A00001";
                    row.TotalPcs = row_selected.No_of_Fish_Required.ToString();
                    row.ProductionDate = string.Format("{0:dd.MM.yyyy}", row_selected.Production_Date);
                    row.BestBefore = string.Format("{0:dd.MM.yyyy}", row_selected.Expiry_Date);
                    row.HalalLogo = false; 
                    //hide as per request on 26/01/2021 start
                    row.Company = ""; //row.Company = SelectedLine.CompanyName;
                                      //hide as per request on 26/01/2021 end
                    row.StoreTemperature = SelectedLine.StoreTemp;
                    row.Weight = string.Format("{0:#0.000} {1}", row_selected.Weight, row_selected.Weight_UOM);
                    ds.dtTrayLabel.Rows.Add(row);
                    report.DataSource = ds;
                    ReportPrintTool tool = new ReportPrintTool(report);
                    tool.AutoShowParametersPanel = false;
                    //tool.ShowRibbonPreviewDialog();
                    for (int i = 0; i < Global.DirectDeliveryCartonLabelCopies; i++)
                    {
                        tool.Print(Global.PrinterName);
                    }
                    if (movenext == 1)
                    {
                        OnManualEnterWeight(false);
                    }
                });
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            //IsLoading = false;
        }

        public void PrintCartonLabel()
        {
            decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
            decimal no_of_fishes = ProductTrayWeightLines.Where(r => r.Weight > 0).Sum(r => r.No_of_Fish_Required);

            //if (!IsDirectDelivery)
            //{
            XtraReport report = new XtraReport();
            report = new xrCartonLabel_Format1();
            if (SelectedLine.LabelFormat.Equals("Format2"))
            {
                report = new xrCartonLabel_Format2();
            }
            report.ShowPrintMarginsWarning = false;
            dsTrayLabel ds = new dsTrayLabel();
            dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
            row.ItemCode = SelectedLine.No;
            row.ItemDescription = SelectedLine.Description;
            row.BatchOrLotNo = "";
            row.Ingredients = "";
            row.ShowBalance = false;
            row.ProductionDate = string.Format("{0:dd.MM.yyyy}", DateTime.Now.Date);
            row.BestBefore = string.Format("{0:dd.MM.yyyy}", ExpiryDate);
            row.StoreTemperature = SelectedLine.StoreTemp;
            row.TotalPcs = no_of_fishes.ToString();
            row.Weight = string.Format("{0:#0.000} {1}", total_wt, SelectedLine.Weight_UOM);
            row.BarcodeNo = SelectedLine.Document_No;
            row.HalalLogo = false;
            //hide as per request on 26/01/2021 start
            row.Company = ""; //row.Company = SelectedLine.CompanyName;
           //hide as per request on 26/01/2021 end
            row.ItemMode = "Weight";
            row.SizeAndPackaging = "";
            row.ShowCartonNo = false;
            //row.HalalLogo = SelectedLine.HalalLogo;
            ds.dtTrayLabel.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog(); 
            for (int i = 0; i < Global.FreshItemCartonLabelCopies; i++)
            {
                tool.Print(Global.PrinterName);
            }
            //} 
        }

        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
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

        [ServiceProperty(Key = "RemarksDialogService")]
        protected virtual IDialogService RemarksDialogService { get { return null; } }
        public void ShowrRemarksForm()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            RemarksViewModel vm = new RemarksViewModel(SelectedLine.PageRemarks);
            RemarksDialogService.ShowDialog(null, title: "Remarks", viewModel: vm);
            App.Current.MainWindow.Effect = null;
        }

        [ServiceProperty(Key = "ItemLedgerDialogService")]
        protected virtual IDialogService ItemLedgerDialogService { get { return null; } }
        public WS_Item_Ledger_Entry SelectedLedger { get; set; }
        public void OpenLedger()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            LookupItemBalanceModel vm = new LookupItemBalanceModel(SelectedLine.No);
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
            row.Source_Item_No = SelectedLine.No;
            row.Source_Table_ID = SelectedLedger.SourceTableID;
            row.Source_Table_IDSpecified = true;
            row.Receipt_Date = SelectedLedger.Posting_Date;
            row.Vendor_No = SelectedLedger.Source_No;
            row.Vendor_Name = SelectedLedger.VendorName;
        }
    }
}