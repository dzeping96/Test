using AsteriskSnorrefood.Service.ProductWeightDetailService;
using AsteriskSnorrefood.Service.ProducWeightRequestService;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class UnPacking : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate();
        public UnPacking()
        {
            Loading = true;
            LoadingCarton = true;
            InitializeComponent();
            DevExpress.Xpf.Core.DXGridDataController.DisableThreadingProblemsDetection = true;
            EventManager.RegisterClassHandler(typeof(TextEdit), FrameworkElement.GotFocusEvent,
         new RoutedEventHandler((s, e) =>
         {
             TextEdit editor = (TextEdit)s;
             editor.Dispatcher.BeginInvoke(new SimpleDelegate(editor.SelectAll));
         }));
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            txtWeight.Focus();
            UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
            model.Refresh();
             
        }
        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading)
            {
                Loading = false;
                return;
            }
            WS_Product_Wt_Request line = (WS_Product_Wt_Request)e.NewItem;
            UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
            model.ExecuteRowSelectedCommand(line);
        }



        private void gcPackaging_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            gcPackaging.UpdateTotalSummary();

            if (!gcPackaging.IsLoaded) return;
            if (e.OldItem != null && e.OldItem.Equals(e.NewItem)) return;
            WS_Product_Tray_Weight line = (WS_Product_Tray_Weight)e.OldItem;
            if (line == null) return;
            if (line.Key != null)
            {
                UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
                model.UpdateSelectedDetail(line);
            }
            //model.EnableCard = true;
        }

        private void TableView_CellValueChanging(object sender, CellValueChangedEventArgs e)
        {
            // view.PostEditor();
            gcPackaging.UpdateTotalSummary();
        }



        private void TextEdit_Spin(object sender, SpinEventArgs e)
        {
            e.Handled = true;
        }

        private void TextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
                model.ScanWeight(txtQty.Text,txtWeight.Text);
                txtWeight.Text = "";
                txtQty.Text = "1";
                txtWeight.Focus();
            }
        }

        private void gcCarton_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (!gcCarton.IsLoaded) return;
            if (e.OldItem != null && e.OldItem.Equals(e.NewItem)) return;
            WS_Product_Weight_Detail line = (WS_Product_Weight_Detail)e.NewItem;
            UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
            model.ExecuteCartonRowSelectedCommand(line);
        }

        private void TableView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tx = e.OriginalSource as TextBox;
            if (tx == null) return;
            var te = tx.DataContext as TextEdit;
            var dt = te.DataContext as EditGridCellData;
            if (dt.Column.FieldName == "Weight" || dt.Column.FieldName == "No_of_Fish_Required")
            {
                if (e.Key == Key.Enter)
                {
                    UnPackingViewModel viewModel = this.DataContext as UnPackingViewModel;
                    if (viewModel != null)
                    {
                        viewModel.OnManualEnterWeight();
                    }
                }
            }
        }

        private void gcPackaging_CustomSummary(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (((GridSummaryItem)e.Item).FieldName.Equals("Tray_No"))
            {
                UnPackingViewModel model = (UnPackingViewModel)this.DataContext;
                e.TotalValue = model.GetTotalTray();
                e.TotalValueReady = true;
            }
        }

        //private void TextEdit_GotFocus(object sender, RoutedEventArgs e)
        //{
        //    TextEdit edit = sender as TextEdit;
        //    Dispatcher.Invoke(new Action(() =>
        //    {
        //        edit.SelectionStart = 0;
        //        edit.SelectionLength = edit.Text.Length;
        //    }), DispatcherPriority.ContextIdle, null);
        //}

    }
}
