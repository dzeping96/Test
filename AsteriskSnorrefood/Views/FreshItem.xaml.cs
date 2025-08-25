
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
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
    public partial class FreshItem : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate();
        public FreshItem()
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
            FreshItemViewModel model = (FreshItemViewModel)this.DataContext;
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
            WS_Fresh_Item line = (WS_Fresh_Item)e.NewItem;
            FreshItemViewModel model = (FreshItemViewModel)this.DataContext;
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

        

        private void TableView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var tx = e.OriginalSource as TextBox;
            if (tx == null) return;
            var te = tx.DataContext as TextEdit;
            var dt = te.DataContext as EditGridCellData;
            if (dt.Column.FieldName == "Weight" || dt.Column.FieldName== "No_of_Fish_Required")
            {
                if (e.Key == Key.Enter)
                {
                    FreshItemViewModel viewModel = this.DataContext as FreshItemViewModel;
                    if (viewModel != null)
                    {
                        viewModel.OnManualEnterWeight(true);
                    }
                }
            }
           
        }

        private void textBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            FreshItemViewModel model = (FreshItemViewModel)this.DataContext;
            model.ShowrRemarksForm();
        }

        private void gcPackaging_CustomSummary(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (((GridSummaryItem)e.Item).FieldName.Equals("No_of_Fish_Required")){
                FreshItemViewModel model = (FreshItemViewModel)this.DataContext;
                e.TotalValue = model.GetNoOfFish();
                e.TotalValueReady = true;
            }
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e)
        {
            FreshItemViewModel vm = this.DataContext as FreshItemViewModel;
            vm.OpenLedger();
        }
    }
}
