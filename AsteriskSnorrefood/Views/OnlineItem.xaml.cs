
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using AsteriskSnorreFood.ViewModels;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Grid;
using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AsteriskSnorreFood.Views
{
    /// <summary>
    /// Interaction logic for Warehouse.xaml
    /// </summary>
    public partial class OnlineItem : UserControl
    {
        private bool Loading { get; set; }
        private bool LoadingCarton { get; set; }
        delegate void SimpleDelegate(); 
        public OnlineItem()
        {
            Loading = true;
            LoadingCarton = true;
            InitializeComponent();
            //DevExpress.Xpf.Core.DXGridDataController.DisableThreadingProblemsDetection = true; 
        }

     
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            OnlineItemViewModel model = (OnlineItemViewModel)this.DataContext;
            model.Refresh();
            Dispatcher.Invoke(new Action(() => {
                GridLength len = new GridLength(4, GridUnitType.Star);
                LpScanned.ItemWidth = len;
            }), DispatcherPriority.ContextIdle, null);
            SearchText.Focus();

        }

        private void btnFocusChange_Click(object sender, RoutedEventArgs e)
        {
            //Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() => SearchText.Focus())); 
        }

        private void SearchText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                OnlineItemViewModel model = (OnlineItemViewModel)this.DataContext;
                model.SearchItem();
                SearchText.Focus();
                //Task.Delay(100).ContinueWith(_ =>
                //{
                //    Application.Current.Dispatcher.Invoke(new Action(() =>
                //    {
                //        SearchText.Focus();
                //    }));
                //});
                //btnFocusChange.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                //SearchText.Focus();
                //timer.Interval = TimeSpan.FromSeconds(2);
                //timer.Tick += timer_Tick;
                //timer.Start(); 
            }
        } 
    }
 
}
