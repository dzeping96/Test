using AsteriskSnorrefood.Service.ProductWeightDetailService;
using AsteriskSnorrefood.Service.ProducWeightRequestService;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.WindowsUI.Navigation;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Remarks.xaml
    /// </summary>
    public partial class ReprintPackedCarton : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        public ReprintPackedCarton()
        {
            Loading = true;
            LoadingCarton = true;
            InitializeComponent();
        }
        private void gvOrderLines_SelectedItemChanged(object sender, SelectedItemChangedEventArgs e)
        {
            if (Loading)
            {
                Loading = false;
                return;
            }
            WS_Product_Wt_Request line = (WS_Product_Wt_Request)e.NewItem;
            ReprintPackedCartonViewModel model = (ReprintPackedCartonViewModel)this.DataContext;
            model.ExecuteRowSelectedCommand(line);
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
            ReprintPackedCartonViewModel model = (ReprintPackedCartonViewModel)this.DataContext;
            model.ExecuteCartonRowSelectedCommand(line);
        }

      
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //ReprintPackedCartonViewModel model = (ReprintPackedCartonViewModel)this.DataContext;
            //model.PrintCartonLabel();
        }
        private void gcPackaging_CustomSummary(object sender, DevExpress.Data.CustomSummaryEventArgs e)
        {
            if (((GridSummaryItem)e.Item).FieldName.Equals("Tray_No"))
            {
                ReprintPackedCartonViewModel model = (ReprintPackedCartonViewModel)this.DataContext;
                e.TotalValue = model.GetTotalTray();
                e.TotalValueReady = true;
            }
        }
    } 
}
