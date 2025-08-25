 
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class RawMaterial : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate();
        public RawMaterial()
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
            RawMaterialViewModel model = (RawMaterialViewModel)this.DataContext;
            model.Refresh();
        }

        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading) {
                Loading = false;
                return;
            }
            WS_Fresh_Item line = (WS_Fresh_Item)e.NewItem;
            RawMaterialViewModel model = (RawMaterialViewModel)this.DataContext;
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
                    RawMaterialViewModel viewModel = this.DataContext as RawMaterialViewModel;
                    if (viewModel != null)
                    {
                        viewModel.OnManualEnterWeight(true);
                    }
                }
            }
           
        }

        private void gcPackaging_CustomSummary(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (((GridSummaryItem)e.Item).FieldName.Equals("No_of_Fish_Required"))
            {
                RawMaterialViewModel model = (RawMaterialViewModel)this.DataContext;
                e.TotalValue = model.GetNoOfFish();
                e.TotalValueReady = true;
            }
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e)
        {
            RawMaterialViewModel vm = this.DataContext as RawMaterialViewModel;
            vm.OpenLedger();
        }

    }
}
