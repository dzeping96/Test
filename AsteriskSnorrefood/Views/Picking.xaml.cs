
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class Picking : UserControl
    {  
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate();
        public Picking()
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
            SearchText.Focus();
            PickingViewModel model = (PickingViewModel)this.DataContext;
            model.Refresh();
        }


        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading)
            {
                Loading = false;
                return;
            }
            WS_WH_Pick_List line = (WS_WH_Pick_List)e.NewItem;
            PickingViewModel model = (PickingViewModel)this.DataContext;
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

        private void TextEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PickingViewModel model = (PickingViewModel)this.DataContext;
                model.SearchItem(PickingOptions.EditValue.ToString(), SearchText.Text);
                SearchText.Text = "";
                SearchText.Focus();
            }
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




        private void TableView_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            if (IsDoubleTap(e))
            {
                PickingViewModel model = (PickingViewModel)this.DataContext;
                DataViewBase view = gcPackaging.View;
                WS_WH_ItemPick row = (WS_WH_ItemPick)gcPackaging.GetRow(gcPackaging.GetSelectedRowHandles()[0]);
                if (row.Partial_Carton)
                {
                    model.GotoUnpack();
                }
            }
        }

        private void TableView_RowDoubleClick(object sender, RowDoubleClickEventArgs e)
        {
            PickingViewModel model = (PickingViewModel)this.DataContext;
            DataViewBase view = gcPackaging.View;
            WS_WH_ItemPick row = (WS_WH_ItemPick)gcPackaging.GetRow(gcPackaging.GetSelectedRowHandles()[0]);
            if (row.Partial_Carton)
            {
                model.GotoUnpack();
            }
        }



        private void PickingOptions_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            btnFocusChange.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }

        private void btnFocusChange_Click(object sender, RoutedEventArgs e)
        {
            //SearchText.Focus();
            Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() => SearchText.Focus()));
        }

        private void AppBarButton_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() => SearchText.Focus()));
        }

        private void TableView_PreviewTouchDown_1(object sender, TouchEventArgs e)
        {
            if (IsDoubleTap(e))
            {
                PickingViewModel model = (PickingViewModel)this.DataContext;
                DataViewBase view = gvOrderLines.View;
                WS_WH_Pick_List row = (WS_WH_Pick_List)gvOrderLines.GetRow(gvOrderLines.GetSelectedRowHandles()[0]);
                model.ShowUpdateLineForm(row);
            }
        }

        private void TableView_RowDoubleClick_1(object sender, RowDoubleClickEventArgs e)
        {
            PickingViewModel model = (PickingViewModel)this.DataContext;
            DataViewBase view = gvOrderLines.View;
            WS_WH_Pick_List row = (WS_WH_Pick_List)gvOrderLines.GetRow(gvOrderLines.GetSelectedRowHandles()[0]);
            model.ShowUpdateLineForm(row);
        }


        private void textBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            PickingViewModel model = (PickingViewModel)this.DataContext;
            model.ShowrRemarksForm();
        }

        private void textBox_PreviewTouchDown(object sender, TouchEventArgs e)
        {
            if (IsDoubleTap(e))
            {
                PickingViewModel model = (PickingViewModel)this.DataContext;
                model.ShowrRemarksForm();
            }
        }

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


    public class EventFocusAttachment
    {
        public static Control GetElementToFocus(Button button)
        {
            return (Control)button.GetValue(ElementToFocusProperty);
        }

        public static void SetElementToFocus(Button button, Control value)
        {
            button.SetValue(ElementToFocusProperty, value);
        }

        public static readonly DependencyProperty ElementToFocusProperty =
            DependencyProperty.RegisterAttached("ElementToFocus", typeof(Control),
            typeof(EventFocusAttachment), new UIPropertyMetadata(null, ElementToFocusPropertyChanged));

        public static void ElementToFocusPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                button.Click += (s, args) =>
                {
                    Control control = GetElementToFocus(button);
                    if (control != null)
                    { 
                        control.Focus();
                    }
                };
            }
        }
       
    }
}
