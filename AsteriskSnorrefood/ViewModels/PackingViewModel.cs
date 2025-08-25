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
using DevExpress.XtraReports.UI;
using DevExpress.Mvvm.DataAnnotations;
using System.Windows.Media.Effects;

namespace AsteriskSnorreFood.ViewModels
{
    public class PackingViewModel : BaseModel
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
        public ICommand GenerateCartonNoCommand { get; private set; }

        public ICommand PrintLabelCommand { get; private set; }
        public ICommand PrintCartonLabelCommand { get; private set; }
        public ICommand PrintCustomerCommand { get; private set; }
        public ICommand RePrintCartonLabelCommand { get; private set; }



        private ProductWeightRequestBiz ObjProductWeightRequestBiz { get; set; }
        private ProductWeightDetailBiz ObjProductCartonBiz { get; set; }
        private ProductTrayWeightBiz ObjProductTrayWeightBiz { get; set; }
        private CodeUnitBiz ObjCU { get; set; }



        public PackingViewModel()
        {
            ExpiryDate = DateTime.Now.Date.AddDays(Global.PackingBestBefore);
            RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            DeleteDetailCommand = new DelegateCommand<int>(DeleteDetail);
            GenerateCartonNoCommand = new DelegateCommand(GetCartonNo);
            PrintLabelCommand = new DelegateCommand<object>(PrintLabel);
            PrintCartonLabelCommand = new DelegateCommand(PrintCartonLabel);
            RePrintCartonLabelCommand = new DelegateCommand(ShowRePrintWindow);
            PrintCustomerCommand = new DelegateCommand(PrintCustomer);

            ObjProductWeightRequestBiz = new ProductWeightRequestBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductCartonBiz = new ProductWeightDetailBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjCU = new CodeUnitBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
            ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            //BindOrderGrid();
            //SetViewLoad();
        }


        private void SetViewLoad()
        {
            try
            {
                if (SelectedLine != null)
                {
                    var list_carton = ObjProductCartonBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No, false).OrderBy(r => r.Detail_Line_No).ToList();
                    ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>(list_carton);
                    if (list_carton.Count > 0)
                    {
                        SelectedCarton = list_carton.OrderByDescending(r => r.Detail_Line_No).FirstOrDefault();
                    }
                    else
                    {
                        SelectedCarton = null;
                    }
                    //else
                    //{
                    //    AddProductCartonNewLine();
                    //}
                    RaisePropertyChanged("ProductCartonLines");
                    //BindProductTrayGrid();
                    EnableCard = true;
                }
                else
                {
                    ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
                    RaisePropertyChanged("ProductCartonLines");
                    //BindProductTrayGrid();
                }

            }
            catch (Exception ex)
            {
                IsLoading = false;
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
                //foreach (var ctn in ProductCartonLines)
                //{
                //    ctn.Selected = false;
                //}
                //bool bind_grid = false;
                //if (SelectedCarton != null)
                //{
                //    if (SelectedCarton.Detail_Line_No != carton.Detail_Line_No)
                //    {
                //        bind_grid = true;
                //    }
                //}
                //SelectedCarton = carton;
                //if (bind_grid)
                //{
                //    BindProductTrayGrid();
                //}
                BindProductTrayGrid();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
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

        public void HotKeyF3()
        {
            if (SelectedLine != null)
            {
                var prev_item = ProductTrayWeightLines.Where(r => r.Key != null).OrderByDescending(r => r.Tray_No).FirstOrDefault();
                if (prev_item != null)
                {
                    SelectedDetail.Weight = prev_item.Weight;
                    OnManualEnterWeight(true);
                }
            }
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
            SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
            SelectedDetail.Expiry_DateSpecified = true;
            SelectedDetail.Production_Date = DateTime.Now.Date;
            SelectedDetail.Production_DateSpecified = true;
            UpdateCurrentDetail();
            Console.Beep(1000, 500);
            var o = new int[] { SelectedDetail.Tray_No, 0 };
            if (print)
            {
                PrintLabel(o);
            }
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

        public void ScanWeight(string qty, string wt)
        {
            decimal wt_captured;
            int qty_captured;
            bool isNumericWt = decimal.TryParse(wt, out wt_captured);
            bool isNumericQty = int.TryParse(qty, out qty_captured);
            if (SelectedLine != null && SelectedDetail != null && isNumericWt)
            {
                for (int i = 0; i < qty_captured; i++)
                {
                    SelectedDetail.Date_Weight = DateTime.Now.Date;
                    SelectedDetail.Date_WeightSpecified = true;
                    //SelectedDetail.Total_Tray = isNumericQty ? Convert.ToInt32(qty) : 1;
                    //SelectedDetail.Total_TraySpecified = true;
                    SelectedDetail.Total_Tray = 1;
                    SelectedDetail.Total_TraySpecified = true;
                    SelectedDetail.Weight = Convert.ToDecimal(wt);
                    SelectedDetail.WeightSpecified = true;
                    SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                    SelectedDetail.Time_WeightSpecified = true;
                    SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
                    SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
                    SelectedDetail.Expiry_Date = ExpiryDate;
                    SelectedDetail.Expiry_DateSpecified = true;
                    SelectedDetail.Production_Date = DateTime.Now.Date;
                    SelectedDetail.Production_DateSpecified = true;

                    var o = new int[] { SelectedDetail.Tray_No, 0 };
                    if (SelectedDetail.Key != null)
                    {
                        OnManualEnterWeight(true);
                    }
                    else
                    {
                        PrintLabel(o);
                        AddProductTrayWeightNewLine();
                    }
                }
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
                UpdateCurrentCarton();
            }
        }

        private void UpdateCurrentCarton()
        {
            decimal total_wt = ProductTrayWeightLines.Sum(r => r.Weight);
            SelectedCarton.Weight = total_wt;
            SelectedCarton.WeightSpecified = true;
            SelectedCarton.Date_Weight = DateTime.Now.Date;
            SelectedCarton.Date_WeightSpecified = true;
            SelectedCarton.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
            SelectedCarton.Time_WeightSpecified = true;
            SelectedCarton.Weight_UOM = SelectedLine.Weight_UOM;
            SelectedCarton.Expiry_Date = ExpiryDate;
            SelectedCarton.Expiry_DateSpecified = true;
            var temp = SelectedCarton;
            ObjProductCartonBiz.Update(ref temp);
            SelectedCarton = temp;
            UpdateCartonList();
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
                        SelectedDetail.Weight = SelectedDetail.Weight - SelectedLine.TareWeight;
                        SelectedDetail.WeightSpecified = true;
                        SelectedDetail.Date_Weight = DateTime.Now.Date;
                        SelectedDetail.Date_WeightSpecified = true;
                        SelectedDetail.Time_Weight = new DateTime(1754, 1, 1).Add(DateTime.Now.TimeOfDay);
                        SelectedDetail.Time_WeightSpecified = true;
                        SelectedDetail.Weight_UOM = SelectedLine.Weight_UOM;
                        SelectedDetail.Nav_Carton_No = SelectedCarton.Nav_Carton_No;
                        SelectedDetail.Expiry_Date = ExpiryDate;
                        SelectedDetail.Expiry_DateSpecified = true;
                        SelectedDetail.Production_Date = DateTime.Now.Date;
                        SelectedDetail.Production_DateSpecified = true;
                        //Console.Beep(1000, 500);
                        var o = new int[] { SelectedDetail.Tray_No, 0 };

                        if (SelectedDetail.Key != null)
                        {
                            OnManualEnterWeight(true);
                        }
                        else
                        {
                            PrintLabel(o);
                            //Thread.Sleep(1000);
                            AddProductTrayWeightNewLine();
                            //Console.Beep(1000, 500); 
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

        private void BindOrderGrid()
        {
            try
            {
                var orders = ObjProductWeightRequestBiz.GetPendingProduction();
                OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
                foreach (var item in orders)
                    OrderLines.Add(item);
                SelectedLine = orders.FirstOrDefault();
                RaisePropertyChanged("OrderLines");
                RaisePropertyChanged("SelectedLine");
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        public void DeleteCarton(int detail_lineNo)
        {
            var carton = ProductCartonLines.SingleOrDefault(r => r.Detail_Line_No == detail_lineNo);
            if (DXMessageBox.Show(string.Format("Are you sure want to delete carton no. :{0}?", carton.Nav_Carton_No), "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                IsLoading = true;
                ObjCU.DeleteCarton(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No, detail_lineNo);
                SetViewLoad();
                BindProductTrayGrid();
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsLoading = false;
        }

        public void ExecuteRowSelectedCommand(object row)
        {
            try
            {
                if (row == null) return;
                IsLoading = true;
                SelectedLine = (WS_Product_Wt_Request)row;
                RaisePropertyChanged("SelectedLine");
                SetViewLoad();
                BindProductTrayGrid();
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
            if (row == null) return;
            SelectCarton((WS_Product_Weight_Detail)row);
        }

        public void Refresh()
        {
            var tempSelectedLine = SelectedLine;
            var tempSelectedCarton = SelectedCarton;
            var tempSelectedDetail = SelectedDetail;

            IsLoading = true;
            SelectedLine = null;
            SelectedDetail = null;
            SelectedCarton = null;
            //if (IsButtonRefresh)
            //{
            ObjProductWeightRequestBiz = new ProductWeightRequestBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductCartonBiz = new ProductWeightDetailBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjProductTrayWeightBiz = new ProductTrayWeightBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            //}
            OrderLines = new ObservableCollection<WS_Product_Wt_Request>();
            ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>();
            ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>();
            RaisePropertyChanged("ProductCartonLines");
            RaisePropertyChanged("ProductTrayWeightLines");
            EnableCard = false;
            //if (IsButtonRefresh)
            //{
            BindOrderGrid();
            //} 
            //Document Type,Document No.,Document Line No.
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
            RaisePropertyChanged("SelectedLine");
            SetViewLoad();
            //Document Type,Document No.,Document Line No.,Detail Line No.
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
            BindProductTrayGrid();
            //Document Type, Document No.,Document Line No.,Detail Line No.,Tray No.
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
            try
            {
                if (SelectedLine != null && SelectedCarton != null)
                {
                    var product_weight_lines = ObjProductTrayWeightBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, Convert.ToInt32(SelectedLine.Document_Line_No), SelectedCarton.Detail_Line_No);
                    ProductTrayWeightLines = new ObservableCollection<WS_Product_Tray_Weight>(product_weight_lines);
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
                IsLoading = false;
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

        public void AddProductCartonNewLine()
        {
            try
            {
                var row_insert = ProductCartonLines.OrderByDescending(r => r.Detail_Line_No).FirstOrDefault();
                if (row_insert != null)
                {
                    if (row_insert.Key == null)
                    {
                        ObjProductCartonBiz.Insert(ref row_insert);
                    }
                }
                var line_no = ProductCartonLines.Count == 0 ? 0 : ProductCartonLines.Max(r => r.Detail_Line_No);
                if (SelectedLine == null) return;
                WS_Product_Weight_Detail row_new = new WS_Product_Weight_Detail()
                {
                    Date_Weight = DateTime.Now.Date,
                    Date_WeightSpecified = true,
                    Detail_Line_No = line_no + 1,
                    Detail_Line_NoSpecified = true,
                    Document_Line_No = Convert.ToInt32(SelectedLine.Document_Line_No),
                    Document_Line_NoSpecified = true,
                    Document_No = SelectedLine.Document_No,
                    Document_Type = (AsteriskSnorrefood.Service.ProductWeightDetailService.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.ProductWeightDetailService.Document_Type), SelectedLine.Document_Type.ToString()),
                    Document_TypeSpecified = true,
                    Processing_Required = false,
                    Weight_UOM = SelectedLine.Weight_UOM,
                    Processing_RequiredSpecified = true,
                };
                ProductCartonLines.Add(row_new);
                SelectedCarton = ProductCartonLines.LastOrDefault();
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
                var row_insert = ProductTrayWeightLines.OrderByDescending(r => r.Tray_No).FirstOrDefault();
                if (row_insert != null)
                {
                    if (row_insert.Key == null)
                    {
                        var temp = SelectedCarton;
                        if (SelectedCarton.Key == null)
                        {
                            ObjProductCartonBiz.Insert(ref temp);
                            SelectedCarton = temp;
                        }
                        ObjProductTrayWeightBiz.Insert(ref row_insert);
                        var item = ProductTrayWeightLines.SingleOrDefault(r => r.Tray_No == row_insert.Tray_No);
                        var index = ProductTrayWeightLines.IndexOf(item);
                        ProductTrayWeightLines[index] = row_insert;
                        UpdateCurrentCarton();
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
                    Expiry_Date = ExpiryDate,
                    Expiry_DateSpecified = true,
                    Processing_RequiredSpecified = true,
                    Nav_Carton_No = SelectedCarton.Nav_Carton_No
                };
                //ObjProductWeightBiz.Insert(ref row_new);
                ProductTrayWeightLines.Add(row_new);
                RaisePropertyChanged("ProductTrayWeightLines");
                SelectedDetail = ProductTrayWeightLines.LastOrDefault();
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
                        UpdateCurrentCarton();
                        SelectedDetail = ProductTrayWeightLines.LastOrDefault();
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

        public void GetCartonNo()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to generate new carton id?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }

                IsLoading = true;
                SelectedLine.Lot_No = (SelectedLine.Lot_No ?? "");
                ObjCU.CreateCartonRequst(SelectedLine.Document_No, SelectedLine.Document_Line_No, SelectedLine.Lot_No);

                var list_carton = ObjProductCartonBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No, false).OrderBy(r => r.Detail_Line_No).ToList();
                ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>(list_carton);
                RaisePropertyChanged("ProductCartonLines");
                if (list_carton.Count > 0)
                {
                    SelectedCarton = ProductCartonLines.OrderByDescending(r => r.Detail_Line_No).FirstOrDefault();
                }
                else
                {
                    SelectedCarton = null;
                }
                BindProductTrayGrid();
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
                if (ProductTrayWeightLines == null) throw new Exception("Please generate at least one carton.");
                List<WS_Product_Tray_Weight> lstTempTray = ProductTrayWeightLines.Where(r => r.Weight <= 0 && r.Key != null).ToList();
                if (lstTempTray.Count > 0) throw new Exception("Zero weight not allowed.");
                if (DXMessageBox.Show("Are you sure want to submit?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                IsLoading = true;
                if (SelectedLine == null) throw new Exception("Please select a order.");
                List<int> carton_ids = new List<int>();
                if (ProductTrayWeightLines != null)
                {
                    lstTempTray = ProductTrayWeightLines.Where(r => r.Weight != 0 && r.Key != null).ToList();
                    ObjProductTrayWeightBiz.UpdateMultiple(ref lstTempTray);
                    foreach (var tray in lstTempTray)
                    {
                        carton_ids.Add(tray.Detail_Line_No);
                    }
                }

                if (ProductCartonLines != null)
                {
                    List<WS_Product_Weight_Detail> lstTempCarton = ProductCartonLines.Where(r => r.Nav_Carton_No == string.Empty && carton_ids.Contains(r.Detail_Line_No)).ToList();
                    if (lstTempCarton.Count > 0) throw new Exception("Please generate the carton id.");
                    lstTempCarton = ProductCartonLines.Where(r => r.Key != null).ToList();
                    foreach (var carton in lstTempCarton)
                    {
                        if (carton.Weight <= 0)
                        {
                            throw new Exception(string.Format("Carton no. {0} Zero weight not allowed.", carton.Nav_Carton_No));
                        }
                    }
                    ObjProductCartonBiz.UpdateMultiple(ref lstTempCarton);
                    foreach (var carton in lstTempCarton)
                    {
                        ObjCU.CompletePacking(carton.Nav_Carton_No, carton.Weight);
                    }
                }
                else
                {
                    throw new Exception("Please generate at least one carton.");
                }

                SelectedLine.Weighting_Status = Weighting_Status.WeightConfirmed;
                SelectedLine.Weighting_StatusSpecified = true;
                SelectedLine.Date_Weight = DateTime.Now;
                SelectedLine.Date_WeightSpecified = true;
                SelectedLine.Packing_Completed = true;
                SelectedLine.Packing_CompletedSpecified = true;
                WS_Product_Wt_Request temp = SelectedLine;
                ObjProductWeightRequestBiz.Update(ref temp);
                SuccessToaster.Toast(this.ParentModel.View, "Success", "Data has been updated successfully.", position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
                SelectedLine = null;
                SelectedCarton = null;
                SelectedDetail = null;
                Refresh();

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
                    row.Ingredients = SelectedLine.Ingredients;
                    row.ShowBalance = false;
                    //row.BarcodeNo = Truncate( string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No),12);
                    //row.BarcodeNo = string.Format("{0}-{1}", SelectedLine.Document_No, SelectedLine.Lot_No);
                    row.BarcodeNo = string.Format("{0}", row_selected.Weight);
                    //row.BarcodeNo = "W17A0001-P17A00001";
                    row.ProductionDate = string.Format("{0:dd.MM.yyyy}", row_selected.Production_Date);
                    row.BestBefore = string.Format("{0:dd.MM.yyyy}", row_selected.Expiry_Date);
                    row.HalalLogo = SelectedLine.HalalLogo;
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
                    //tool.ShowRibbonPreviewDialog();
                    //for (int i = 0; i < Global.PackingCartonLabelCopies; i++)
                    //{
                    tool.Print(Global.PrinterName);
                    //} 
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

        public decimal GetTotalTray()
        {
            if (ProductTrayWeightLines == null) return 0;
            decimal total = ProductTrayWeightLines.Where(r => r.Key != null).Count();
            return total;
        }

        public void PrintCartonLabel()
        {
            try
            {
                if (DXMessageBox.Show("Are you sure want to print the carton?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                {
                    return;
                }
                if (SelectedCarton == null)
                {
                    throw new Exception("Please select a carton.");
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
                row.ShowBalance = false;
                //hide as per request on 26/01/2021 start
                row.Company = ""; //row.Company = SelectedLine.CompanyName;
                //hide as per request on 26/01/2021 end
                //row.Ingredients = SelectedLine.Ingredients;  
                row.ProductionDate = string.Format("{0:dd.MM.yyyy}", DateTime.Now.Date);
                row.BestBefore = string.Format("{0:dd.MM.yyyy}", ExpiryDate);
                row.StoreTemperature = SelectedLine.StoreTemp;
                row.SizeAndPackaging = SelectedLine.PackagingSize;
                row.TotalPcs = ProductTrayWeightLines.Where(r => r.Key != null).Count().ToString();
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
                for (int i = 0; i < Global.PackingCartonLabelCopies; i++)
                {
                    tool.Print(Global.PrinterName);
                }

                //SelectedLine.Date_Weight = DateTime.Now;
                //SelectedLine.Date_WeightSpecified = true;
                //SelectedLine.Packing_Completed = true;
                //SelectedLine.Packing_CompletedSpecified = true;
                //WS_Product_Wt_Request temp = SelectedLine;
                //ObjProductWeightRequestBiz.Update(ref temp);
                //var item = OrderLines.SingleOrDefault(r => r.Document_No == temp.Document_No && r.Document_Type==temp.Document_Type && r.Document_Line_No_==temp.Document_Line_No_);
                //var index = OrderLines.IndexOf(item);
                //OrderLines[index] = temp;

                //ObjCU.CompletePacking(SelectedCarton.Nav_Carton_No, SelectedCarton.Weight);
                //var list_carton = ObjProductCartonBiz.GetMultiple(SelectedLine.Document_Type.ToString(), SelectedLine.Document_No, SelectedLine.Document_Line_No_, false).OrderBy(r => r.Detail_Line_No).ToList();
                //ProductCartonLines = new ObservableCollection<WS_Product_Weight_Detail>(list_carton);
                //RaisePropertyChanged("ProductCartonLines");
                //if (list_carton.Count > 0)
                //{
                //    SelectedCarton = list_carton.OrderByDescending(r => r.Detail_Line_No).FirstOrDefault();
                //}
                //else
                //{
                //    SelectedCarton = null;
                //}
                //BindProductTrayGrid(); 
            }
            catch (Exception ex)
            {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

        private void UpdateCartonList()
        {
            var carton = ProductCartonLines.SingleOrDefault(r => r.Detail_Line_No == SelectedCarton.Detail_Line_No);
            var idx = ProductCartonLines.IndexOf(carton);
            ProductCartonLines[idx] = SelectedCarton;
        }

        [ServiceProperty(Key = "RemarksDialogService")]
        protected virtual IDialogService RemarksDialogService { get { return null; } }


        public void ShowrRemarksForm()
        {
            if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            RemarksViewModel vm = new RemarksViewModel(SelectedLine.SizePackaging);
            RemarksDialogService.ShowDialog(null, title: "Remarks", viewModel: vm);
            App.Current.MainWindow.Effect = null;
            System.GC.Collect();
        }

        [ServiceProperty(Key = "RePrintDialogService")]
        protected virtual IDialogService RePrintDialogService { get { return null; } }
        public void ShowRePrintWindow()
        {
            //if (SelectedLine == null) return;
            App.Current.MainWindow.Effect = new BlurEffect();
            ReprintPackedCartonViewModel vm = new ReprintPackedCartonViewModel();
            RePrintDialogService.ShowDialog(null, title: "Reprint Carton", viewModel: vm);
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
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
            IsLoading = false;
        }

    }
}