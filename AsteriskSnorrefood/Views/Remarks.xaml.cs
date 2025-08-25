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
    public partial class Remarks : UserControl, INavigationAware
    {
        private RemarksViewModel model { get; set; }
        public Remarks()
        {
            InitializeComponent();
            model = (RemarksViewModel)this.DataContext;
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
    }
}
