using AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.WindowsUI.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Remarks.xaml
    /// </summary>
    public partial class LookupItemBalance : UserControl, INavigationAware
    {
        private LookupItemBalanceModel model { get; set; } 
        public LookupItemBalance()
        { 
            InitializeComponent();
            model = (LookupItemBalanceModel)this.DataContext;
        }
        public void NavigatedTo(DevExpress.Xpf.WindowsUI.Navigation.NavigationEventArgs e)
        {
            if (this.DataContext == null)
            {
                DataContext = e.Parameter;
            } 
        }

        public void NavigatingFrom(NavigatingEventArgs e)
        {

        }
        private void OnCloseExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            LookupItemBalanceModel model = (LookupItemBalanceModel)this.DataContext;
            model.SelectedDetail = null;
            Window.GetWindow(this).Close(); 
        }

        public void NavigatedFrom(DevExpress.Xpf.WindowsUI.Navigation.NavigationEventArgs e)
        {

        }
        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DataViewBase view = gcItems.View;
            WS_Item_Ledger_Entry row =(WS_Item_Ledger_Entry)gcItems.GetRow(gcItems.GetSelectedRowHandles()[0]);
            LookupItemBalanceModel model = (LookupItemBalanceModel)this.DataContext;
            model.SelectedDetail = row;
            Window.GetWindow(this).Close();
        }
    }
}
