using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_Sales_Header_Service;
using AsteriskSnorrefood.Service.WS_Sales_Line_Service;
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
    public class OnlineItemViewModel : BaseModel
    {
        public List<WS_Sales_Line> SalesLines { get; set; }
        public ObservableCollection<WS_Sales_Line> OrderLines { get; set; }
        public ObservableCollection<WS_Sales_Line> ScannedLines { get; set; }

        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        public ICommand PrintCustomerLabelCommand { get; private set; }
        public ICommand PrintLabelCommand { get; private set; }

        private SalesLineBiz ObjSalesLineBiz { get; set; }

        public string DocNo { get; set; }
        public string DocType { get; set; }

        private string qtyText;
        public string QtyText
        {
            get { return qtyText; }
            set
            {
                qtyText = value;
                RaisePropertyChanged("QtyText");
            }
        }

        public OnlineItemViewModel()
        {
            QtyText = "1";
            DeleteDetailCommand = new DelegateCommand<WS_Sales_Line>(DeleteDetail);
            PrintCustomerLabelCommand = new DelegateCommand(PrintCustomer);
            ObjSalesLineBiz = new SalesLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
        }

        public void Back()
        {
            //serialPort.Close();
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

        public void ResetFilter(string doctype, string docno)
        {
            ShowBackButton = true;
            DocNo = docno;
            DocType = doctype;
            Refresh();
        }


        private void BindGrid()
        {
            try
            {
                SalesLines = ObjSalesLineBiz.GetAll("Order", DocNo);
                var OLines = SalesLines.Where(r => r.Quantity != r.Scanned_Qty);
                OrderLines = new ObservableCollection<WS_Sales_Line>(OLines);
                var SLines = SalesLines.Where(r => r.Scanned_Qty > 0).ToList();
                ScannedLines = new ObservableCollection<WS_Sales_Line>(SLines);
                RaisePropertyChanged("OrderLines");
                RaisePropertyChanged("ScannedLines");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void SearchItem()
        {

            try
            {
                decimal qtyCaptured;
                bool isNumericQty = Decimal.TryParse(QtyText, out qtyCaptured);
                if (!isNumericQty) throw new Exception("Invalid qty.");
                if (!string.IsNullOrEmpty(SearchText))
                {
                    var rows = OrderLines.Where(r => r.ItemBarcode == SearchText && r.RemainingQtyScan > 0).ToList();
                    if (rows.Count == 0) throw new Exception("Item not found.");
                    var RemQty = OrderLines.Where(r => r.ItemBarcode == SearchText && r.RemainingQtyScan > 0).Sum(r => r.RemainingQtyScan);
                    if (qtyCaptured > RemQty) throw new Exception("Qty scanned more than ordered qty.");
                    foreach (var row in rows)
                    {
                        var line = ObjSalesLineBiz.Get("Order", DocNo, row.Line_No);
                        if (qtyCaptured <= line.RemainingQtyScan)
                        {
                            line.Scanned_Qty += qtyCaptured;
                            ObjSalesLineBiz.Update(ref line);
                            qtyCaptured = 0;
                        }
                        else
                        {
                            line.Scanned_Qty += line.RemainingQtyScan;
                            ObjSalesLineBiz.Update(ref line);
                            qtyCaptured -= line.RemainingQtyScan;
                        }
                        if (qtyCaptured == 0) break;
                    }
                    BindGrid();
                    SearchText = null;
                    QtyText = "1";
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                SearchText = null;
            }
        }

        private void SetViewLoad()
        {
            try
            {
                EnableCard = true;
                BindGrid();
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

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



        public void Refresh()
        {

            IsLoading = false;
            var tmpSearch = SearchText;
            SearchText = "";
            SearchText = tmpSearch;
            BindGrid();
        }



        public void DeleteDetail(WS_Sales_Line Row)
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to delete?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (ScannedLines != null)
                {
                    //var item = ScannedLines.SingleOrDefault(r => r.Line_No == Row.Line_No);
                    var line = ObjSalesLineBiz.Get("Order", DocNo, Row.Line_No);
                    line.Scanned_Qty = 0;
                    ObjSalesLineBiz.Update(ref line);
                    BindGrid();
                }
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsLoading = false;
        }

        private void PrintCustomer()
        {
            if (SalesLines == null) return;
            if (SalesLines.Count() == 0) return;
            if (DXMessageBox.Show("Are you sure want to print?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
            IsLoading = true;
            var ObjHeader = new SalesHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            var Header = ObjHeader.Get("Order", DocNo);
            xrCustomer report = new xrCustomer();
            report.ShowPrintMarginsWarning = false;
            dsCustomer ds = new dsCustomer();
            dsCustomer.dtCustomerRow row = (dsCustomer.dtCustomerRow)ds.dtCustomer.NewRow();
            row.CustomerType = Header.CustomerType;
            row.CustomerName = Header.CustName;
            row.AddressLine1 = Header.CustAddr;
            row.PostalCode = Header.CustPostalCode;
            row.DeliveryZone = Header.CustZone;
            row.ExtDocumentNo = Header.ExtDocNo;
            row.SalesOrderNo = Header.No;
            ds.dtCustomer.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            tool.Print(Global.PrinterName);
            IsLoading = false;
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
                foreach (var line in SalesLines)
                {
                    if (line.RemainingQtyScan > 0)
                    {
                        throw new Exception(string.Format("Order Scanning not yet completed. {0}", ""));
                    }
                }
                var ObjHeader = new SalesHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                var order = ObjHeader.Get("Order", DocNo);
                order.Order_Processing_Status = Order_Processing_Status.CheckOut;
                order.Order_Processing_StatusSpecified = true;
                order.Order_Processed_by = Global.LoggedInEmployee;
                order.Order_Processed_Date = DateTime.Now.Date;
                order.Order_Processed_DateSpecified = true;
                DateTime DefDate = new DateTime(1754, 1, 1).Date;
                DateTime nav_time = DefDate.Add(DateTime.Now.TimeOfDay);
                order.Order_Processed_Time = nav_time;
                order.Order_Processed_TimeSpecified = true;
                ObjHeader.Update(ref order);
                Back();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsLoading = false;
        }

    }
}