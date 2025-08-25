using AsteriskSnorrefood.Service.ProductWeightDetailService;
using AsteriskSnorrefood.Service.ProducWeightRequestService;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using DevExpress.Mvvm.UI.Interactivity;
using System.Threading;
using System.Windows.Threading;
using System.Diagnostics; 

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class Packing : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate();
        public Packing()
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
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.Refresh();
            Dispatcher.Invoke(new Action(() => {
                GridLength len = new GridLength(4, GridUnitType.Star);
                LpTrays.ItemWidth = len;
            }), DispatcherPriority.ContextIdle, null);
         
        }


        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading) {
                Loading = false;
                return;
            }
            WS_Product_Wt_Request line = (WS_Product_Wt_Request)e.NewItem;
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.ExecuteRowSelectedCommand(line);
            model.EnableCard = true;
        } 

        private void gcPackaging_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            gcPackaging.UpdateTotalSummary();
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

        private void gcCarton_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (!gcCarton.IsLoaded) return;
            if (e.OldItem != null && e.OldItem.Equals(e.NewItem)) return;
            WS_Product_Weight_Detail line = (WS_Product_Weight_Detail)e.NewItem;
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.ExecuteCartonRowSelectedCommand(line);
            model.EnableCard = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataViewBase view = gcCarton.View;
            WS_Product_Weight_Detail row =(WS_Product_Weight_Detail) gcCarton.GetRow(gcCarton.GetSelectedRowHandles()[0]);
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.ExecuteCartonRowSelectedCommand(row);
            model.EnableCard = true;
        }

        private void TableView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tx = e.OriginalSource as TextBox;
            if (tx == null) return;
            var te = tx.DataContext as TextEdit;
            var dt = te.DataContext as EditGridCellData;
            if (dt.Column.FieldName == "Weight")
            {
                if (e.Key == Key.Enter)
                {
                    PackingViewModel viewModel = this.DataContext as PackingViewModel;
                    if (viewModel != null)
                    {
                        viewModel.OnManualEnterWeight(true);
                    }
                }
            }
           
        }

        private void textBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.ShowrRemarksForm();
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
          
        private void textBox_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            if (IsDoubleTap(e))
            {
                PackingViewModel model = (PackingViewModel)this.DataContext;
                model.ShowrRemarksForm();
            }
        }

        private void Button_Click_Carton(object sender, RoutedEventArgs e)
        {
            var detail_no= ((Button)sender).Tag;
            PackingViewModel model = (PackingViewModel)this.DataContext;
            model.DeleteCarton(Convert.ToInt32(detail_no));
            e.Handled = true;
        }

        private void gcPackaging_CustomSummary(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (((GridSummaryItem)e.Item).FieldName.Equals("Tray_No"))
            {
                PackingViewModel model = (PackingViewModel)this.DataContext;
                e.TotalValue = model.GetTotalTray();
                e.TotalValueReady = true;
            }
        }


        private void TextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PackingViewModel model = (PackingViewModel)this.DataContext;
                model.ScanWeight(txtQty.Text, txtWeight.Text);
                txtWeight.Text = "";
                txtQty.Text = "1";
                txtWeight.Focus();
            }
        }

    }


    public class CloseByEscapeBehavior : Behavior<DXDialogWindow>
    {
        DXDialogWindow Window { get { return AssociatedObject; } }

        protected override void OnAttached()
        {
            base.OnAttached();
            Window.PreviewKeyDown += OnPreviewKeyDown;
        }

        protected override void OnDetaching()
        {
            Window.PreviewKeyDown -= OnPreviewKeyDown;
            base.OnDetaching();
        }

        void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                Window.Close();
        }
    }
}
