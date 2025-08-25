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
using AsteriskSnorrefood.Service.ProductWeightDetailService;
using System.Windows;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using DevExpress.XtraReports.UI;
using DevExpress.Mvvm.DataAnnotations;
using System.Windows.Media.Effects;
using AsteriskSnorrefood.Service.WS_Packing_Search_Service;
using AsteriskSnorrefood.Service.ProducWeightRequestService;

namespace AsteriskSnorreFood.ViewModels
{
    public class ReprintPackedCartonViewModel : BaseModel
    {
        //Weighing Machine 
        private SerialPort serialPort { get; set; }
        //Weighing Machine  
        //public ObservableCollection<WS_Packing_Search> OrderLines { get; set; }
        public ObservableCollection<WS_Product_Wt_Request> OrderLines { get; set; }
        public ObservableCollection<WS_Product_Weight_Detail> ProductCartonLines { get; set; }
        public ObservableCollection<WS_Product_Tray_Weight> ProductTrayWeightLines { get; set; }

        //public WS_Packing_Search SelectedLine { get; set; }
        public WS_Product_Wt_Request SelectedLine { get; set; }
        //private ProductWeightRequestSearchBiz ObjProductWeightRequestBiz { get; set; } 
        private ProductWeightRequestBiz ObjProductWeightRequestBiz { get; set; }
        private ProductWeightDetailBiz ObjProductCartonBiz { get; set; }
        private ProductTrayWeightBiz ObjProductTrayWeightBiz { get; set; }
        private CodeUnitBiz ObjCU { get; set; }

        public ICommand PrintLabelCommand { get; private set; }


        public ReprintPackedCartonViewModel()
        {
            SelectedDate = DateTime.Now.Date;
            //ObjProductWeightRequestBiz = new ProductWeightRequestSearchBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductWeightRequestBiz = new ProductWeightRequestBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductCartonBiz = new ProductWeightDetailBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjCU = new CodeUnitBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            //OrderLines = new ObservableCollection<WS_Packing_Search>();
            OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
            ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();

            PrintLabelCommand = new DelegateCommand<object>(PrintLabel);
            BindOrderGrid();
            SetViewLoad();
        }

        private void SetViewLoad()
        {
            try
            {
                if (SelectedLine != null)
                {
                    var list_carton = ObjProductCartonBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No, true).OrderBy(r => r.Detail_Line_No).ToList();
                    ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>(list_carton);
                    if (list_carton.Count > 0)
                    {
                        SelectedCarton = list_carton.OrderByDescending(r => r.Detail_Line_No).FirstOrDefault();
                    }
                    else
                    {
                        SelectedCarton = null;
                    }
                    RaisePropertyChanged("ProductCartonLines");
                }

            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }



        public virtual void SelectCarton(WS_Product_Weight_Detail carton)
        {
            try
            {
                if (carton == null) return;
                IsLoading = true;
                BindProductTrayGrid();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
            IsLoading = false;
        }


        private void ReloadData()
        {
            SelectedLine = null;
            BindOrderGrid();
            SetViewLoad();
        }

        private void BindOrderGrid()
        {
            try
            {
                if (ObjProductWeightRequestBiz == null) return;
                var orders = ObjProductWeightRequestBiz.GetCompletedRequest(SelectedDate);
                OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
                foreach (var item in orders)
                    OrderLines.Add(item);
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

        private void BindProductTrayGrid()
        {
            try
            {
                if (SelectedLine != null && SelectedCarton != null)
                {
                    var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, Convert.ToInt32(SelectedLine.Document_Line_No), SelectedCarton.Detail_Line_No);
                    ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>(product_weight_lines);
                    RaisePropertyChanged("ProductTrayWeightLines");
                }
                else
                {
                    ProductTrayWeightLines = null;
                    SelectedDetail = null;
                    SelectedCarton = null;
                    RaisePropertyChanged("ProductTrayWeightLines");
                }
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }


        public void ExecuteRowSelectedCommand(object row)
        {
            try
            {
                IsLoading = true;
                SelectedLine = (WS_Product_Wt_Request)row;
                RaisePropertyChanged("SelectedLine");
                SetViewLoad();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

        public void ExecuteCartonRowSelectedCommand(object row)
        {
            SelectCarton((WS_Product_Weight_Detail)row);

        }

        public decimal GetTotalTray()
        {
            if (ProductTrayWeightLines == null) return 0;
            decimal total = ProductTrayWeightLines.Where(r => r.Key != null).Count();
            return total;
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

        private DateTime _selectedDate;
        public DateTime SelectedDate
        {
            get { return _selectedDate; }
            set
            {
                _selectedDate = value;
                RaisePropertyChanged("SelectedDate");
                ReloadData();
            }
        }


        private WS_Product_Weight_Detail _selectedCarton;
        public WS_Product_Weight_Detail SelectedCarton
        {
            get { return _selectedCarton; }
            set
            {
                if (SelectedCarton != null) SelectedCarton.Selected = false;
                _selectedCarton = value;
                RaisePropertyChanged("SelectedCarton");
                if (SelectedCarton != null) SelectedCarton.Selected = true;
            }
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
                    if (row_selected.Weight <= 0) return;
                    XtraReport report = new XtraReport();
                    report = new xrProductionLine_Format1();
                    if (SelectedLine.LabelFormat.Equals("Format2"))
                    {
                        report = new xrProductionLine_Format2();
                    }
                    report.ShowPrintMarginsWarning = false;
                    dsTrayLabel ds = new dsTrayLabel();
                    dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
                    row.ItemCode = SelectedLine.Item_No;
                    row.ItemDescription = SelectedLine.Item_Description;
                    row.BatchOrLotNo = SelectedLine.Lot_No;
                    row.ShowBalance = false;
                    row.Ingredients = SelectedLine.Ingredients;
                    //row.BarcodeNo = Truncate( string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No),12);
                    //row.BarcodeNo = string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No);
                    row.BarcodeNo = string.Format("{0}", row_selected.Weight);
                    //row.BarcodeNo = "W17A0001-P17A00001";
                    row.ProductionDate = string.Format("{0:dd.MM.yyyy}", row_selected.Production_Date);
                    row.BestBefore = string.Format("{0:dd.MM.yyyy}", row_selected.Expiry_Date);
                    row.HalalLogo = SelectedLine.HalalLogo;
                    //row.Company = SelectedLine.CompanyName;
                    //hide as per request on 26/01/2021 start
                    row.Company = ""; //row.Company = SelectedLine.CompanyName;
                                      //hide as per request on 26/01/2021 end
                    row.SizeAndPackaging = SelectedLine.PackagingSize;
                    row.StoreTemperature = SelectedLine.StoreTemp;
                    row.DocNo = string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No);
                    row.Weight = string.Format("{0:#0.000} {1}", row_selected.Weight, row_selected.Weight_UOM);
                    ds.dtTrayLabel.Rows.Add(row);
                    report.DataSource = ds;
                    ReportPrintTool tool = new ReportPrintTool(report);
                    tool.AutoShowParametersPanel = false;
                    tool.Print(Global.PrinterName);
                });
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        public void PrintCartonLabel()
        {
            if (DXMessageBox.Show("Are you sure want to print the carton?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
            {
                IsLoading = true;
                XtraReport report = new XtraReport();
                report = new xrCartonLabel_Format1();
                if (SelectedLine.LabelFormat.Equals("Format2"))
                {
                    report = new xrCartonLabel_Format2();
                }
                report.ShowPrintMarginsWarning = false;
                dsTrayLabel ds = new dsTrayLabel();
                dsTrayLabel.dtTrayLabelRow row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
                row.ItemCode = SelectedLine.Item_No;
                row.ItemDescription = SelectedLine.Item_Description;
                row.BatchOrLotNo = SelectedLine.Lot_No;
                row.Ingredients = "";
                row.ShowBalance = false;
                //hide as per request on 26/01/2021 start
                row.Company = ""; //row.Company = SelectedLine.CompanyName;
                //hide as per request on 26/01/2021 end
                //row.Ingredients = SelectedLine.Ingredients; 

                row.ProductionDate = string.Format("{0:dd.MM.yyyy}", SelectedCarton.Packing_Completed_Date);
                row.BestBefore = string.Format("{0:dd.MM.yyyy}", SelectedCarton.Expiry_Date);
                row.StoreTemperature = SelectedLine.StoreTemp;

                var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, Convert.ToInt32(SelectedLine.Document_Line_No), SelectedCarton.Detail_Line_No);
                row.TotalPcs = product_weight_lines.Count().ToString();
                row.Weight = string.Format("{0:#0.000} {1}", SelectedCarton.Weight, SelectedCarton.Weight_UOM);
                row.ItemMode = "Weight";
                row.BarcodeNo = SelectedCarton.Nav_Carton_No;
                row.HalalLogo = SelectedLine.HalalLogo;
                row.ShowCartonNo = true;
                row.CartonNo = SelectedCarton.CartonNo;
                ds.dtTrayLabel.Rows.Add(row);
                report.DataSource = ds;
                ReportPrintTool tool = new ReportPrintTool(report);
                tool.AutoShowParametersPanel = false;
                //tool.ShowRibbonPreviewDialog();
                tool.Print(Global.PrinterName);
                IsLoading = false;
            });
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}