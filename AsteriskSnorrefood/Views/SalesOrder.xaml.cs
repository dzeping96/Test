
using AsteriskSnorrefood.Service.WS_Sales_Header_Service;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class SalesOrder : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        public SalesOrder()
        {
            Loading = true;
            LoadingCarton = true;
            InitializeComponent();
            DevExpress.Xpf.Core.DXGridDataController.DisableThreadingProblemsDetection = true;
           
        }
 
 
        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading) {
                Loading = false;
                return;
            }
            WS_Sales_Header line = (WS_Sales_Header)e.NewItem;  
            SalesOrderViewModel model = (SalesOrderViewModel)this.DataContext;
            model.ExecuteRowSelectedCommand(line); 
        }
         

        private readonly Stopwatch _doubleTapStopwatch = new Stopwatch();
        private Point _lastTapLocation;

        public static double GetDistanceBetweenPoints(Point p, Point q)
        {
            double a = p.X - q.X;
            double b = p.Y - q.Y;
            double distance = Math.Sqrt(a * a + b * b);
            return distance;
        }
        private bool IsDoubleTap(TouchEventArgs e)
        {
            Point currentTapPosition = e.GetTouchPoint(this).Position;
            bool tapsAreCloseInDistance = GetDistanceBetweenPoints(currentTapPosition, _lastTapLocation) < 40;
            _lastTapLocation = currentTapPosition;

            TimeSpan elapsed = _doubleTapStopwatch.Elapsed;
            _doubleTapStopwatch.Restart();
            bool tapsAreCloseInTime = (elapsed != TimeSpan.Zero && elapsed < TimeSpan.FromSeconds(0.7));

            return tapsAreCloseInDistance && tapsAreCloseInTime;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            searchControl.Focus(); 
        }

    

        private void ComboBoxEdit_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Delete && e.Key != Key.Back)
                return;

            ComboBoxEdit edit = (ComboBoxEdit)sender;
            if (!edit.AllowNullInput || edit.SelectionLength != edit.Text.Length)
                return;

            edit.EditValue = null;
            e.Handled = true;

        }




        //private void TableView_PreviewTouchDown(object sender, TouchEventArgs e)
        //{
        //    if (IsDoubleTap(e))
        //    {
        //        SalesOrderViewModel model = (SalesOrderViewModel)this.DataContext;
        //        DataViewBase view = gcPackaging.View;
        //        WS_WH_ItemPick row = (WS_WH_ItemPick)gcPackaging.GetRow(gcPackaging.GetSelectedRowHandles()[0]);
        //        if (row.Partial_Carton)
        //        {
        //            model.GotoUnpack();
        //        }
        //    }
        //}

        //private void TableView_RowDoubleClick(object sender, RowDoubleClickEventArgs e)
        //{
        //    PickingViewModel model = (PickingViewModel)this.DataContext;
        //    DataViewBase view = gcPackaging.View;
        //    WS_WH_ItemPick row = (WS_WH_ItemPick)gcPackaging.GetRow(gcPackaging.GetSelectedRowHandles()[0]);
        //    if (row.Partial_Carton)
        //    {
        //        model.GotoUnpack();
        //    }
        //}


        //private void TableView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        //{
        //    var tx = e.OriginalSource as TextBox;
        //    if (tx == null) return;
        //    var te = tx.DataContext as TextEdit;
        //    var dt = te.DataContext as EditGridCellData;
        //    if (dt.Column.FieldName == "Weight" || dt.Column.FieldName== "No_of_Fish_Required")
        //    {
        //        if (e.Key == Key.Enter)
        //        {
        //            FreshItemViewModel viewModel = this.DataContext as FreshItemViewModel;
        //            if (viewModel != null)
        //            {
        //                viewModel.OnManualEnterWeight(true);
        //            }
        //        }
        //    }

        //}

        //private void textBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    FreshItemViewModel model = (FreshItemViewModel)this.DataContext;
        //    model.ShowrRemarksForm();
        //}


    }
}
