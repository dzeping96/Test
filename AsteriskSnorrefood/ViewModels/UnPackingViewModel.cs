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
using AsteriskSnorrefood.Service.ProducWeightRequestService;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using DevExpress.XtraReports.UI;

namespace AsteriskSnorreFood.ViewModels
{
    public class UnPackingViewModel : BaseModel
    {
        //Weighing Machine 
        private SerialPort serialPort { get; set; }
        //Weighing Machine  
        public ObservableCollection<WS_Product_Wt_Request> OrderLines { get; set; }
        public ObservableCollection<WS_Product_Weight_Detail> ProductCartonLines { get; set; }
        public ObservableCollection<WS_Product_Tray_Weight> ProductTrayWeightLines { get; set; }

        public WS_Product_Wt_Request SelectedLine { get; set; }
        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        //public ICommand GenerateCartonNoCommand { get; private set; }
        //public ICommand SelectCartonCommand { get; private set; }
        public ICommand PrintLabelCommand { get; private set; }
        public ICommand PrintCartonLabelCommand { get; private set; }
        public ICommand PrintCustomerCommand { get; private set; }
        public ICommand BackCommand { get; private set; }

        private ProductWeightRequestBiz ObjProductWeightRequestBiz { get; set; }
        private ProductWeightDetailBiz ObjProductCartonBiz { get; set; }
        private ProductTrayWeightBiz ObjProductTrayWeightBiz { get; set; }

        public string DocType { get; set; }
        public string DocNo { get; set; }
        public string LineNo { get; set; }

        public void OnManualEnterWeight()
        {
            //if (!SelectedLine.Fixed_Weight_Product && SelectedDetail.Weight <= 0) return;
            if (SelectedDetail.Weight <= 0) return;
            SelectedDetail.WeightSpecified = true;
            SelectedDetail.No_of_Fish_RequiredSpecified = true;
            SelectedDetail.Date_Weight = DateTime.Now.Date;
            SelectedDetail.Date_WeightSpecified = true;
            SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
            SelectedDetail.Time_WeightSpecified = true;
            SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
            SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
            UpdateCurrentDetail();
            //if (SelectedDetail.Key != null)
            //{
            //    var temp_tray = SelectedDetail;
            //    ObjProductTrayWeightBiz.Update(ref temp_tray);
            //    //SelectedDetail = temp_tray;
            //    var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == SelectedDetail.Tray_No);
            //    var index = ProductTrayWeightLines.IndexOf(item);
            //    //ProductTrayWeightLines[index] = SelectedDetail;
            //    ProductTrayWeightLines[index] = temp_tray;
            //    decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
            //    SelectedCarton.Weight = total_wt;
            //    SelectedCarton.WeightSpecified = true;

            //    SelectedCarton.Date_Weight = DateTime.Now.Date;
            //    SelectedCarton.Date_WeightSpecified = true;

            //    SelectedCarton.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
            //    SelectedCarton.Time_WeightSpecified = true;
            //    SelectedCarton.Weight_UOM = SelectedLine.Weight_UOM;
            //    var temp = SelectedCarton;
            //    ObjProductCartonBiz.Update(ref temp);
            //    SelectedCarton = temp;
            //}
            Console.Beep(1000, 500);
            var o = new int[] { SelectedDetail.Tray_No, 0 };
            Thread.Sleep(1000);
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
                SelectedDetail.Key = temp_tray.Key;
                var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == SelectedDetail.Tray_No);
                var index = ProductTrayWeightLines.IndexOf(item);
                ProductTrayWeightLines[index] = SelectedDetail;
                decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                SelectedCarton.RemovedWeight = total_wt;
                //UpdateCurrentCarton();
            }
        }

        //private void UpdateCurrentCarton()
        //{
        //    decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
        //    SelectedCarton.Weight = total_wt;
        //    SelectedCarton.WeightSpecified = true;
        //    SelectedCarton.Date_Weight = DateTime.Now.Date;
        //    SelectedCarton.Date_WeightSpecified = true;
        //    SelectedCarton.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
        //    SelectedCarton.Time_WeightSpecified = true;
        //    SelectedCarton.Weight_UOM = SelectedLine.Weight_UOM; 
        //    SelectedCarton.Expiry_DateSpecified = true;
        //    var temp = SelectedCarton;
        //    ObjProductCartonBiz.Update(ref temp);
        //    SelectedCarton = temp;  
        //}

        private void MoveNextLine()
        {
            var index = ProductTrayWeightLines.IndexOf(SelectedDetail);
            if (ProductTrayWeightLines.ElementAtOrDefault(index + 1) != null)
            {
                SelectedDetail = ProductTrayWeightLines[index + 1];
                if (SelectedDetail.Weight > 0) MoveNextLine();
            }
        }

        public UnPackingViewModel()
        {
            RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            DeleteDetailCommand = new DelegateCommand<int>(DeleteDetail);
            //GenerateCartonNoCommand = new DelegateCommand(GetCartonNo); 

            //SelectCartonCommand = new DelegateCommand<WS_Product_Weight_Detail>(SelectCarton); 
            PrintCartonLabelCommand = new DelegateCommand(PrintCartonLabel);
            PrintCustomerCommand = new DelegateCommand(PrintCustomer);
            BackCommand = new DelegateCommand(GotoPickingScreen);

            ObjProductWeightRequestBiz = new ProductWeightRequestBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductCartonBiz = new ProductWeightDetailBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
            ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            //BindOrderGrid();
            //SetViewLoad();
        }

        private void GotoPickingScreen()
        {
            serialPort.Close();
            int linno = Convert.ToInt32(LineNo);
            ParentModel.LoadPickingScreen(DocType, DocNo, FromSalesOrder, linno);
        }

        private void SetViewLoad()
        {
            if (SelectedLine != null)
            {
                var list_carton = ObjProductCartonBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No, false).OrderBy(r => r.Detail_Line_No).ToList();
                ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
                foreach (var carton in list_carton)
                {
                    if (string.IsNullOrEmpty(carton.Nav_Carton_No)) continue;
                    carton.ItemManagmentMode = SelectedLine.ItemManagmentMode;
                    ProductCartonLines.Add(carton);
                }
                if (ProductCartonLines.Count > 0)
                {
                    SelectedCarton = ProductCartonLines.FirstOrDefault();

                }
                RaisePropertyChanged("ProductCartonLines");
                BindProductTrayGrid();
                EnableCard = true;
            }
        }

        public virtual void SelectCarton(WS_Product_Weight_Detail carton)
        {
            if (carton == null) return;
            IsLoading = true;
            //foreach (var ctn in ProductCartonLines)
            //{
            //    ctn.Selected = false;
            //}
            //bool bind_grid = true;
            //if (SelectedCarton.Detail_Line_No != carton.Detail_Line_No)
            //{
            //    bind_grid = true;
            //}
            //SelectedCarton = carton;
            //if (bind_grid)
            //{
            BindProductTrayGrid();
            //}
            IsLoading = false;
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
                        SelectedDetail.Weight = Convert.ToDecimal(data);
                        SelectedDetail.WeightSpecified = true;
                        SelectedDetail.Date_Weight = DateTime.Now.Date;
                        SelectedDetail.Date_WeightSpecified = true;
                        SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                        SelectedDetail.Time_WeightSpecified = true;
                        SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
                        SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
                        if (SelectedDetail.Key != null)
                        {
                            OnManualEnterWeight();
                        }
                        else
                        {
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

        public void ScanWeight(string qty, string wt)
        {
            decimal wt_captured;
            int qty_captured;
            bool isNumericWt = decimal.TryParse(wt, out wt_captured);
            bool isNumericQty = int.TryParse(qty, out qty_captured);
            if (SelectedLine != null && SelectedDetail != null && isNumericWt)
            {

                SelectedDetail.Date_Weight = DateTime.Now.Date;
                SelectedDetail.Date_WeightSpecified = true;
                SelectedDetail.Total_Tray = isNumericQty ? Convert.ToInt32(qty) : 1;
                SelectedDetail.Total_TraySpecified = true; 
                //if (SelectedLine.ItemManagmentMode.Equals("Qty"))
                //{
                //    SelectedDetail.Weight = Convert.ToDecimal(string.Format("{0:#0} {1}", qty_captured));
                //}
                //else
                //{
                    SelectedDetail.Weight = SelectedDetail.Total_Tray * Convert.ToDecimal(wt);
               // }
                SelectedDetail.WeightSpecified = true;
                SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                SelectedDetail.Time_WeightSpecified = true;
                SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
                SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
                if (SelectedDetail.Key != null)
                {
                    OnManualEnterWeight();
                }
                else
                {
                    AddProductTrayWeightNewLine();
                }
            }
        }

        private void BindOrderGrid()
        {
            try
            {
                var orders = ShowBackButton ? ObjProductWeightRequestBiz.GetPendingDelivery(DocType, DocNo, LineNo) : ObjProductWeightRequestBiz.GetPendingDelivery();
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
            //SelectedCarton = (WS_Product_Weight_Detail)row;
            //RaisePropertyChanged("SelectedCarton");
            //BindProductTrayGrid();
            //EnableCard = true;
            SelectCarton((WS_Product_Weight_Detail)row);
        }

        public void Refresh()
        {
            try
            {
                var tempSelectedLine = SelectedLine;
                var tempSelectedCarton = SelectedCarton;
                var tempSelectedDetail = SelectedDetail;

                IsLoading = true;
                SelectedLine = null;
                SelectedDetail = null;
                SelectedCarton = null;

                ObjProductWeightRequestBiz = new ProductWeightRequestBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                ObjProductCartonBiz = new ProductWeightDetailBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

                OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
                ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
                ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
                RaisePropertyChanged("ProductCartonLines");
                RaisePropertyChanged("ProductTrayWeightLines");
                EnableCard = false;
                BindOrderGrid();
                if (tempSelectedLine != null)
                {
                    SelectedLine = OrderLines.SingleOrDefault(r => r.Document_Type == tempSelectedLine.Document_Type && r.Document_No == tempSelectedLine.Document_No && r.Document_Line_No == tempSelectedLine.Document_Line_No);
                }
                else
                {

                    if (OrderLines != null)
                    {
                        SelectedLine = OrderLines.FirstOrDefault();
                    }
                }
                SetViewLoad();
                if (tempSelectedCarton != null)
                {
                    SelectedCarton = ProductCartonLines.SingleOrDefault(r => r.Document_Type == tempSelectedCarton.Document_Type && r.Document_No == tempSelectedCarton.Document_No && r.Document_Line_No == tempSelectedCarton.Document_Line_No && r.Detail_Line_No == tempSelectedCarton.Detail_Line_No);
                }
                else
                {
                    if (ProductCartonLines != null)
                    {
                        SelectedCarton = ProductCartonLines.LastOrDefault();
                    }
                }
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
                SearchText = "";
                RaisePropertyChanged("SelectedLine");
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
            var tmpSearch = SearchText;
            SearchText = "";
            SearchText = tmpSearch;
        }

        private void BindProductTrayGrid()
        {
            try
            {
                if (SelectedLine != null && SelectedCarton != null)
                {
                    var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, Convert.ToInt32(SelectedLine.Document_Line_No), SelectedCarton.Detail_Line_No);
                    ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>(product_weight_lines);
                    SelectedCarton.RemovedWeight = ProductTrayWeightLines.Sum(r => r.Weight);
                    AddProductTrayWeightNewLine();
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

        public bool FromSalesOrder { get; set; }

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

        public void UpdateSelectedDetail(object row)
        {
            try
            {
                var row_old = (WS_Product_Tray_Weight)row;
                var row_update = ProductTrayWeightLines.Where(r => r.Tray_No == row_old.Tray_No).FirstOrDefault();
                if (row_update == null) return;
                ObjProductTrayWeightBiz.Update(ref row_update);
                var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == row_update.Tray_No);
                var index = ProductTrayWeightLines.IndexOf(item);
                ProductTrayWeightLines[index] = row_update;
                decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                SelectedCarton.RemovedWeight = total_wt;
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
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
                        //  if((row_insert.Weight == 0 && !SelectedLine.Fixed_Weight_Product) || (row_insert.No_of_Fish_Required == 0 && SelectedLine.Fixed_Weight_Product))
                        if (row_insert.Weight == 0 && !SelectedLine.Fixed_Weight_Product)
                        {
                            Thread.Sleep(50);
                            SelectedDetail = ProductTrayWeightLines.LastOrDefault();
                            return;
                        }

                        if (row_insert.Key == null)
                        {
                            if (SelectedCarton.Weight < (SelectedCarton.RemovedWeight + row_insert.Weight))
                            {
                                ProductTrayWeightLines.OrderByDescending(r => r.Tray_No).FirstOrDefault().Weight = 0;
                                throw new Exception("Insufficient quantity in the carton!");
                            }
                            row_insert.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
                            ObjProductTrayWeightBiz.Insert(ref row_insert);
                            var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == row_insert.Tray_No);
                            var index = ProductTrayWeightLines.IndexOf(item);
                            ProductTrayWeightLines[index] = row_insert;
                            decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                            SelectedCarton.RemovedWeight = total_wt;
                        }
                    }
                    if (SelectedCarton == null) return;
                    var line_no = ProductTrayWeightLines.Count == 0 ? 0 : ProductTrayWeightLines.Where(r => r.Detail_Line_No == SelectedCarton.Detail_Line_No).Max(r => r.Tray_No);
                    WS_Product_Tray_Weight row_new = new WS_Product_Tray_Weight()
                    {
                        Date_Weight = DateTime.Now.Date,
                        Date_WeightSpecified = true,
                        Detail_Line_No = SelectedCarton.Detail_Line_No,
                        Detail_Line_NoSpecified = true,
                        Tray_No = line_no + 1,
                        Tray_NoSpecified = true,
                        Document_Line_No = Convert.ToInt32(SelectedLine.Document_Line_No),
                        Document_Line_NoSpecified = true,
                        Document_No = SelectedLine.Document_No,
                        Document_Type = (AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WSProductTrayWeightService.Document_Type), SelectedLine.Document_Type.ToString()),
                        Document_TypeSpecified = true,
                        Processing_Required = false,
                        Weight_UOM = SelectedLine.Weight_UOM,
                        Processing_RequiredSpecified = true,
                    };
                    ProductTrayWeightLines.Add(row_new);
                    RaisePropertyChanged("ProductTrayWeightLines");
                    Thread.Sleep(50);
                    SelectedDetail = ProductTrayWeightLines.LastOrDefault();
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
                        decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
                        SelectedCarton.RemovedWeight = total_wt;
                        SelectedDetail = ProductTrayWeightLines.LastOrDefault();
                    }
                    if (ProductTrayWeightLines.Count() == 0)
                    {
                        AddProductTrayWeightNewLine();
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
                List<WS_Product_Tray_Weight> lstTempTray = ProductTrayWeightLines.Where(r => r.Weight != 0 & r.Key != null).ToList();
                foreach(var tray in lstTempTray)
                {

                }
                int line_no = 0;
                foreach (var line in lstTempTray)
                {
                    line_no++; 
                    if (SelectedLine.ItemManagmentMode == "Qty")
                    {
                        if (line.Weight % 1 != 0)
                        {
                            throw new Exception(string.Format("Invalid Qty entered at line no {0}", line_no));
                        }
                    }
                }


                decimal pick_qty = SelectedCarton.RemovedWeight;
                //SelectedCarton.Weight = SelectedCarton.Weight - SelectedCarton.RemovedWeight;
                //SelectedCarton.Weight = pick_qty;
                //SelectedCarton.WeightSpecified = true;
                SelectedCarton.Date_Weight = DateTime.Now.Date;
                SelectedCarton.Date_WeightSpecified = true;
                SelectedCarton.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                SelectedCarton.Time_WeightSpecified = true;
                SelectedCarton.Weight_UOM = SelectedLine.Weight_UOM;
                var tempcarton = SelectedCarton;
                SelectedLine.Weighting_Status = Weighting_Status.WeightConfirmed;
                SelectedLine.Weighting_StatusSpecified = true;
                WS_Product_Wt_Request temp = SelectedLine;
                //update partial carton scan in mobile 
                WareHouseItemPickBiz ObjItemPick = new WareHouseItemPickBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
                WS_WH_ItemPick row_exist = ObjItemPick.GetItemPickByCartonNoDocNo(SelectedLine.Document_No, SelectedLine.Carton_No, SelectedLine.Document_Line_No.ToString());
                if (row_exist != null)
                {
                    row_exist.Qty_Picked = pick_qty;
                    row_exist.Qty_PickedSpecified = true;
                    //row_exist.Carton_Quantity = row_exist.Qty_Pick;
                    //row_exist.Carton_QuantitySpecified = true;
                    row_exist.Carton_Balance_Qty = SelectedCarton.Weight;
                    row_exist.Carton_Balance_QtySpecified = true;
                    ObjItemPick.Update(ref row_exist);
                }
                ObjProductTrayWeightBiz.UpdateMultiple(ref lstTempTray);
                ObjProductCartonBiz.Update(ref tempcarton);
                ObjProductWeightRequestBiz.Update(ref temp);
                SelectedLine = null;
                SelectedDetail = null;
                SelectedCarton = null;
                SuccessToaster.Toast(this.ParentModel.View, "Success", "Data has been updated successfully.", position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
                if (ShowBackButton)
                {
                    GotoPickingScreen();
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
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }
        public decimal GetTotalTray()
        {
            if (ProductTrayWeightLines == null) return 0;
            decimal total = ProductTrayWeightLines.Where(r => r.Key != null).Count();
            return total;
        }
        public void PrintCartonLabel()
        {
            if (DXMessageBox.Show("Are you sure want to complete the carton?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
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
            row.ShowBalance = true;
            //row.Ingredients = SelectedLine.Ingredients; 
            DateTime ProductionDate = DateTime.Now;
            if (SelectedCarton.Packing_Completed_Date.Year != 0001)
            {
                ProductionDate = SelectedCarton.Packing_Completed_Date;
            }
            row.ProductionDate = string.Format("{0:dd.MM.yyyy}", ProductionDate);
            row.BestBefore = string.Format("{0:dd.MM.yyyy}", SelectedCarton.Expiry_Date);
            row.StoreTemperature = SelectedLine.StoreTemp;
            //row.TotalPcs = ProductTrayWeightLines.Where(r => r.Key != null).Count().ToString();
            row.Weight = string.Format("{0:#0.000} {1}", SelectedCarton.Weight - SelectedCarton.RemovedWeight, SelectedCarton.Weight_UOM);
            row.ItemMode = SelectedLine.ItemManagmentMode;
            row.SizeAndPackaging = SelectedLine.PackagingSize;
            if (SelectedLine.ItemManagmentMode.Equals("Qty"))
            {
                row.TotalPcs = string.Format("{0:#0} {1}", SelectedCarton.Weight - SelectedCarton.RemovedWeight, SelectedCarton.Weight_UOM);
            }
            row.BarcodeNo = SelectedCarton.Nav_Carton_No; //suggested length is 14
            row.HalalLogo = SelectedLine.HalalLogo;
            //hide as per request on 26/01/2021 start
            row.Company = ""; //row.Company = SelectedLine.CompanyName;
            //hide as per request on 26/01/2021 end
            row.ShowCartonNo = true;
            row.CartonNo = SelectedCarton.CartonNo;
            ds.dtTrayLabel.Rows.Add(row);
            report.DataSource = ds;
            ReportPrintTool tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog();
            for (int i = 0; i < Global.RePackingCartonLabelCopies; i++)
            {
                tool.Print(Global.PrinterName);
            }

            //print 2
            report = new XtraReport();
            report = new xrCartonLabel_Format1();
            if (SelectedLine.LabelFormat.Equals("Format2"))
            {
                report = new xrCartonLabel_Format2();
            }
            report.ShowPrintMarginsWarning = false;
            ds = new dsTrayLabel();
            row = (dsTrayLabel.dtTrayLabelRow)ds.dtTrayLabel.NewRow();
            row.ItemCode = SelectedLine.Item_No;
            row.ItemDescription = SelectedLine.Item_Description;
            row.BatchOrLotNo = SelectedLine.Lot_No;
            row.Ingredients = SelectedLine.Ingredients;
            //hide as per request on 26/01/2021 start
            row.Company = ""; //row.Company = SelectedLine.CompanyName;
            //hide as per request on 26/01/2021 end
            row.ItemMode = SelectedLine.ItemManagmentMode;
            row.ShowBalance = false;
            row.ProductionDate = string.Format("{0:dd.MM.yyyy}", ProductionDate);
            row.BestBefore = string.Format("{0:dd.MM.yyyy}", SelectedCarton.Expiry_Date);
            row.StoreTemperature = SelectedLine.StoreTemp;
            row.TotalPcs = ProductTrayWeightLines.Where(r => r.Key != null).Count().ToString();
            row.Weight = string.Format("{0} {1}", SelectedCarton.RemovedWeight, SelectedCarton.Weight_UOM);
            if (SelectedLine.ItemManagmentMode.Equals("Qty"))
            {
                row.TotalPcs = string.Format("{0:#0} {1}", SelectedCarton.RemovedWeight, SelectedCarton.Weight_UOM);
            }
            row.BarcodeNo = SelectedCarton.Nav_Carton_No; //suggested length is 14
            row.HalalLogo = SelectedLine.HalalLogo;
            row.ShowCartonNo = true;
            row.CartonNo = SelectedCarton.CartonNo;
            ds.dtTrayLabel.Rows.Add(row);
            report.DataSource = ds;
            tool = new ReportPrintTool(report);
            tool.AutoShowParametersPanel = false;
            //tool.ShowRibbonPreviewDialog();
            for (int i = 0; i < Global.RePackingCartonLabelCopies; i++)
            {
                tool.Print(Global.PrinterName);
            }
            IsLoading = false;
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
                row.SalesOrderNo = SelectedLine.Document_No;
                ds.dtCustomer.Rows.Add(row);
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