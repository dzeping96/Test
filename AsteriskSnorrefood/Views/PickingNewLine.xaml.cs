using AsteriskSnorreFood.ViewModels;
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
    public partial class PickingNewLine : UserControl, INavigationAware
    {
        private PickingNewLineModel model { get; set; }
        public PickingNewLine()
        {
            InitializeComponent();
            model = (PickingNewLineModel)this.DataContext;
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
            Window.GetWindow(this).Close(); 
        }

        public void NavigatedFrom(DevExpress.Xpf.WindowsUI.Navigation.NavigationEventArgs e)
        {

        }

        private void AppBarButton_Click(object sender, RoutedEventArgs e)
        {
            model = (PickingNewLineModel)this.DataContext;
            model.IsSave = true;
            Window.GetWindow(this).Close();
        }
    }
}
