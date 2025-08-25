using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_Location_Service;
using AsteriskSnorrefood.Service.WS_Sales_Header_Service;
using AsteriskSnorrefood.Service.WS_Sales_Line_Service;
using AsteriskSnorrefood.Service.WS_Transfer_Line_Service;
using AsteriskSnorrefood.Service.WS_Transfer_Order_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using DevExpress.Mvvm;
using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
namespace AsteriskSnorreFood.ViewModels
{
    public class SalesOrderViewModel : BaseModel
    {
        private SalesHeaderBiz ObjHeader { get; set; }
        private SalesLineBiz ObjLines { get; set; }

        private TransferHeaderBiz ObjXferHeader { get; set; }
        private TransferLineBiz ObjXferLines { get; set; }
        private WareHousePickListBiz ObjWOPick { get; set; }
        public ObservableCollection<WS_Sales_Header> Headers { get; set; }
        public ObservableCollection<WS_Sales_Line> Lines { get; set; }
        public ObservableCollection<WS_Location> Locations { get; set; }
        
        public List<WS_WH_Pick_List> PickList { get; set; }
        public WS_Sales_Header SelectedHeader { get; set; }

        public List<WS_Transfer_Order> TransferHeaderList { get; set; }
        public List<WS_Transfer_Line> TransferLineList { get; set; }

        public ICommand RowSelectedCommand { get; private set; }
        public ICommand DeleteDetailCommand { get; private set; }
        public string SelectedLocation { get; set; }


        public SalesOrderViewModel()
        {
            SelectedLocation = "All";
            ObjHeader = new SalesHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjLines = new SalesLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            ObjXferHeader = new TransferHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjXferLines = new TransferLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            ObjWOPick = new WareHousePickListBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);

            RowSelectedCommand = new DelegateCommand<object>(ExecuteRowSelectedCommand);
            Headers = new ObservableCollection<WS_Sales_Header>();
            Lines = new ObservableCollection<WS_Sales_Line>();
             
            PickList = new List<WS_WH_Pick_List>();
            var locations = new LocationBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword).GetAll();
            locations.Insert(0, new WS_Location() { Code="All",Name="All"});
            Locations = new ObservableCollection<WS_Location>(locations);
            RaisePropertyChanged("Locations");
            BindOrderGrid();
            SetViewLoad();
            //SearchText = "123";
        }

        private void BindOrderGrid()
        {
            try
            {
                var location = "";
                if (SelectedLocation == "All")
                {
                    location = "";
                }
                else
                {
                    location = SelectedLocation ?? "";
                } 
                //var orders = Obj.GetMultiple(DocNo);
                string ship_date = DateTime.Now.ToString("MM/dd/yy"); 
                var List1 = ObjHeader.GetAllByShippingDate(ship_date);
                var List2 = ObjHeader.GetAllOnline(ship_date);
                List2 = List2.Where(r => r.OnlineOrder == true).ToList();
                var orders = List1.Concat(List2).ToList();
                foreach (var item in orders)
                {
                    item.DocumentType = "SO";
                    item.ProductClassification = "Frozen";
                    item.LineNo = "0";
                }
                //Pick List
                PickList = ObjWOPick.GetWorkOrders(ship_date);
                foreach (var item in PickList)
                {
                    if (orders == null) orders = new List<WS_Sales_Header>();
                    var rowexist = orders.SingleOrDefault(r => r.DocumentType == "WORM" && r.No == item.Source_Doc_No);
                    if (rowexist != null) continue;
                    WS_Sales_Header order = new WS_Sales_Header()
                    {
                        No = item.Source_Doc_No,
                        DocumentType = "WORM",
                        Bill_to_Name = item.Sell_to_Customer_Name,
                        Shipment_Date = item.Shipment_Date,
                        Location_Code=item.Location_Code
                    };
                    if (item.Action_Required == AsteriskSnorrefood.Service.WS_WH_PickList_Service.Action_Required.PickedandWeight)
                    {
                        order.ProductClassification = "Fresh";
                    }
                    else
                    {
                        order.ProductClassification = "Frozen";
                    }
                    order.LineNo = item.Source_Line_No.ToString();
                    orders.Add(order);
                }
                //Transfer Order List
                TransferHeaderList = ObjXferHeader.GetAll(ship_date);
                foreach (var item in TransferHeaderList)
                {
                    if (orders == null) orders = new List<WS_Sales_Header>();
                    var rowexist = orders.SingleOrDefault(r => r.DocumentType == "XO" && r.No == item.No);
                    if (rowexist != null) continue;
                    WS_Sales_Header order = new WS_Sales_Header()
                    {
                        No = item.No,
                        DocumentType = "XO",
                        Bill_to_Name = item.Transfer_to_Name,
                        Shipment_Date = item.Shipment_Date,
                        ProductClassification = "Fresh",
                        Location_Code=item.Transfer_from_Code
                    }; 
                    order.LineNo ="0";
                    orders.Add(order);
                }
                orders = orders.Where(r => (r.Location_Code ?? "")!="").ToList();
                orders = orders.Where(r=>(r.Location_Code??"").Contains(location)).OrderBy(r => r.Shipment_Date).ToList();
                Headers = new ObservableCollection<WS_Sales_Header>(orders);
                SelectedHeader = orders.FirstOrDefault();
                RaisePropertyChanged("Headers");
                RaisePropertyChanged("SelectedHeader");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }


        //public void GotoUnpack() {
        //    ParentModel.LoadUnpackingScreen(SelectedLine.DocumentType, SelectedLine.Source_Doc_No, SelectedLine.Source_Line_No.ToString()); 
        //}re


        private void SetViewLoad()
        {
            try
            {
              

                if (SelectedHeader != null)
                {
                    BindLineGrid();
                }
                else
                {
                    EnableDelivery = false;
                    EnableFresh = false;
                    EnablePick = false;
                    Lines = null;
                    SelectedDetail = null;
                    RaisePropertyChanged("Lines");
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }


        private bool enablecompleted;
        public bool EnableCompleted
        {
            get { return enablecompleted; }
            set
            {
                enablecompleted = value;
                RaisePropertyChanged("EnableCompleted");
            }
        }

        private bool enablefresh;
        public bool EnableFresh
        {
            get { return enablefresh; }
            set
            {
                enablefresh = value;
                RaisePropertyChanged("EnableFresh");
            }
        }

        private bool enablepick;
        public bool EnablePick
        {
            get { return enablepick; }
            set
            {
                enablepick = value;
                RaisePropertyChanged("EnablePick");
            }
        }
        private bool enabledelivery;
        public bool EnableDelivery
        {
            get { return enabledelivery; }
            set
            {
                enabledelivery = value;
                RaisePropertyChanged("EnableDelivery");
            }
        }
        private bool enablescan;
        public bool EnableScan
        {
            get { return enablescan; }
            set
            {
                enablescan = value;
                RaisePropertyChanged("EnableScan");
            }
        }

        public void ExecuteRowSelectedCommand(object row)
        {
            try
            {
                SelectedHeader = (WS_Sales_Header)row;
                RaisePropertyChanged("SelectedHeader");
                SetViewLoad();
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }



        public void Fresh()
        {
            ParentModel.LoadFreshItemScreen(SelectedHeader.DocumentType, SelectedHeader.No, true, SelectedHeader.ProductClassification, SelectedHeader.LineNo);
        }

        public void Delivery()
        {
          
                ParentModel.LoadFreshItemScreen(SelectedHeader.DocumentType, SelectedHeader.No, false, SelectedHeader.ProductClassification, SelectedDetail.Line_No.ToString()); 
        }

        public void Pick()
        {
            if (SelectedHeader.ProductClassification.Equals("Fresh") && SelectedHeader.DocumentType=="SO"  || (SelectedHeader.ProductClassification.Equals("Fresh") && SelectedHeader.DocumentType == "XO" && EnableFresh))
            {
                ParentModel.LoadFreshItemScreen(SelectedHeader.DocumentType, SelectedHeader.No, true, SelectedHeader.ProductClassification, SelectedHeader.LineNo);
            }
            else  
            {
                ParentModel.LoadPickingScreen(SelectedHeader.DocumentType, SelectedHeader.No, true, 0);
            }
        }
        public void Scan()
        {

            ParentModel.LoadOnlineScreen(SelectedHeader.DocumentType, SelectedHeader.No);
        }

        public void SetSelectedLine(string doctype, string docno)
        {
            if (string.IsNullOrEmpty(docno)) return;
            SelectedHeader = Headers.SingleOrDefault(r => r.DocumentType == doctype && r.No == docno);
            RaisePropertyChanged("SelectedHeader");
        }

        public void Completed()
        {
            if (SelectedHeader == null) return;
            if (DXMessageBox.Show("Are you sure want to checkout the order?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }
            if (SelectedHeader.DocumentType == "SO")
            {
                var order = ObjHeader.Get(SelectedHeader.DocumentType, SelectedHeader.No);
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
            }
            else if (SelectedHeader.DocumentType == "XO")
            {
                var order = ObjXferHeader.Get(SelectedHeader.No);
                order.Picking_Status = Picking_Status.PickCompleted;
                order.Picking_StatusSpecified = true;
                ObjXferHeader.Update(ref order);
            }
            else
            {
                
                var list = ObjWOPick.GetWorkOrdersByDocNo(SelectedHeader.No);
                foreach (var item in list)
                {
                    item.Completed = true;
                    item.CompletedSpecified = true;
                }
                ObjWOPick.UpdateMultiple(ref list);
            }
            SelectedHeader = null;
            Refresh();
        }

        public void Refresh()
        {
           
            var tempSelected = SelectedHeader;
            EnableFresh = false;
            EnableDelivery = false;
            EnablePick = false;
            IsLoading = true;
            SelectedHeader = null;
            SelectedDetail = null;
            ObjHeader = new SalesHeaderBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjLines = new SalesLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjWOPick = new WareHousePickListBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            Headers = new ObservableCollection<WS_Sales_Header>();
            Lines = new ObservableCollection<WS_Sales_Line>();
            PickList = new List<WS_WH_Pick_List>();
            RaisePropertyChanged("Lines");
            BindOrderGrid();
            if (tempSelected != null)
            {
                SelectedHeader = Headers.SingleOrDefault(r => r.DocumentType == tempSelected.DocumentType && r.No == tempSelected.No);
            }
            else
            {
                if (Headers != null)
                {
                    SelectedHeader = Headers.FirstOrDefault();
                }
            }
            SetViewLoad();
            RaisePropertyChanged("SelectedHeader");
            var tmpSearch = SearchText;
            SearchText = "";
            SearchText = tmpSearch;
            IsLoading = false;
        }
        private void BindLineGrid()
        {
            EnableDelivery = false;
            EnableFresh = false;
            EnablePick = false;
            EnableCompleted = true;
            EnableScan = false;
            try
            {
                if (SelectedHeader != null)
                {
                    //PickList
                    if (SelectedHeader.DocumentType == "SO")
                    {
                        EnableCompleted = true;
                        var list = ObjLines.GetAll("Order", SelectedHeader.No);
                        Lines = new ObservableCollection<WS_Sales_Line>(list);
                        foreach (var line in Lines)
                        {
                            if (line.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick)
                            {
                                EnablePick = true;
                                EnableCompleted = false;
                            }
                            else if (line.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Weigh)
                            {
                                EnableDelivery = true;
                                EnableCompleted = false;
                            }
                            else if (line.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Scan)
                            {
                                EnableScan = true;
                                EnableCompleted = false;
                            }
                        }
                    }
                    else if (SelectedHeader.DocumentType == "XO")
                    {
                        EnableCompleted = true;
                        var list = ObjXferLines.GetAll(SelectedHeader.No);
                        Lines = new ObservableCollection<WS_Sales_Line>();
                        foreach (var line in list)
                        {
                            WS_Sales_Line row = new WS_Sales_Line()
                            {
                                No = line.Item_No,
                                Description = line.Description,
                                Line_No = line.Line_No,
                                Document_No = line.Document_No,
                                Unit_of_Measure = line.Unit_of_Measure,
                                Action_Required = line.Item_Picked ? AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Picked : AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick,
                                Quantity = line.Qty_to_Ship,
                                Remark_for_Warehouse = line.Remark_for_Warehouse
                            };
                            
                            if(line.Production_Classification== AsteriskSnorrefood.Service.WS_Transfer_Line_Service.Production_Classification.Fresh)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Weigh;
                            }
                            if (line.Production_Classification == AsteriskSnorrefood.Service.WS_Transfer_Line_Service.Production_Classification.Frozen)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick;
                            }

                            if (line.Item_Picked && line.Production_Classification == AsteriskSnorrefood.Service.WS_Transfer_Line_Service.Production_Classification.Fresh)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Weighted;
                            }
                            if (line.Item_Picked && line.Production_Classification == AsteriskSnorrefood.Service.WS_Transfer_Line_Service.Production_Classification.Frozen)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Picked;
                            }

                            if (line.Action_Required == AsteriskSnorrefood.Service.WS_Transfer_Line_Service.Action_Required.Prod)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Prod;
                            }

                            if (row.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick)
                            {
                                EnableDelivery = true;
                                EnableCompleted = false;
                            }
                            else if (row.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Weigh)
                            {
                                EnableDelivery = true;
                                EnableCompleted = false;
                            } 
                            Lines.Add(row);
                        }
                    }
                    else
                    {
                        EnableCompleted = false;
                        Lines = new ObservableCollection<WS_Sales_Line>();
                        var list = PickList.Where(r => r.Source_Doc_No == SelectedHeader.No);
                        foreach (var line in list)
                        {
                            WS_Sales_Line row = new WS_Sales_Line()
                            {
                                No = line.Item_No,
                                Description = line.Item_Description,
                                Line_No = line.Source_Line_No,
                                Document_No = line.Source_Doc_No,
                                Unit_of_Measure = line.ItemUOM,
                                Action_Required = line.Picked ? AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Picked : AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick,
                                Quantity = line.Qty_to_Pick,
                                Remark_for_Warehouse = line.Remarks
                            };
                            if(SelectedHeader.DocumentType=="WORM" && SelectedHeader.ProductClassification == "Fresh" && row.Action_Required== AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Weigh;
                            }
                            if (SelectedHeader.DocumentType == "WORM" && SelectedHeader.ProductClassification == "Fresh" && row.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Picked)
                            {
                                row.Action_Required = AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.Weighted;
                            }
                            if (row.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick  )
                            {
                                EnablePick = true;
                                //EnableCompleted = false;
                            }
                            else
                            {
                                EnableCompleted = true;
                            }
                            Lines.Add(row);
                        }
                    }
                    SelectedDetail = Lines.FirstOrDefault();
                    RaisePropertyChanged("Lines");
                }
                else
                {
                    Lines = null;
                    SelectedDetail = null;
                    RaisePropertyChanged("Lines");
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
            }
        }

        private WS_Sales_Line _selectedDetail;

        public WS_Sales_Line SelectedDetail
        {
            get { return _selectedDetail; }
            set
            {
                _selectedDetail = value;
                if (_selectedDetail != null)
                {
                    if (_selectedDetail.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Pick)
                    {
                        EnablePick = true;
                        EnableDelivery = false;
                    }
                    else if (_selectedDetail.Action_Required == AsteriskSnorrefood.Service.WS_Sales_Line_Service.Action_Required.To_Weigh)
                    {
                        EnableDelivery = true;
                        EnablePick = false;
                    }
                    else
                    {
                        EnableDelivery = false;
                        EnablePick = false;
                    }
                } 
                RaisePropertyChanged("SelectedDetail");
            }
        }



        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

    }
}