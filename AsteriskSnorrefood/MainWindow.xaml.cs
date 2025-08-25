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
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Layout.Core;
using AsteriskSnorreFood.ViewModels;
using System.Windows.Forms;
using System.Reflection;

namespace AsteriskSnorreFood
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : DXWindow
    {
        public MainWindow()
        { 
            InitializeComponent(); 
            var model = (MainWindowViewModel)this.DataContext;
            model.View = this;
            string version = string.Format("     [Version: {0:yyyy.MM.dd.HH.mm}]", Assembly.GetExecutingAssembly().GetLinkerTime());
            model.SFTitle = Global.NAV_Company + version;
        }

        private void DXWindow_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key.Equals(Key.F11))
            {
                if (WindowState == WindowState.Maximized && WindowStyle == WindowStyle.None)
                { 
                    this.WindowState = WindowState.Maximized;
                    this.WindowStyle = WindowStyle.SingleBorderWindow;
                    this.ResizeMode = ResizeMode.CanResize; 
                }
                else {
                    this.WindowState = WindowState.Maximized;
                    this.WindowStyle = WindowStyle.None;
                    this.ResizeMode = ResizeMode.NoResize; 
                    //this.IgnoreTaskBarOnMaximize = true;
                }
               
            }
        }

        //private void DXWindow_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        //{
        //    if (e.KeyData == Keys.F11)
        //    {
        //if (_bFullScreenMode == false)
        //{
        //    Form2 f = new Form2();
        //    this.Owner = f;
        //    this = FormBorderStyle.None;
        //    this.Left = (Screen.PrimaryScreen.Bounds.Width / 2 - this.Width / 2);
        //    this.Top = (Screen.PrimaryScreen.Bounds.Height / 2 - this.Height / 2);
        //    f.Show();
        //    _bFullScreenMode = true;
        //    f.KeyUp += new KeyEventHandler(DXWindow_KeyUp);
        //}
        //else
        //{
        //    Form f = this.Owner;
        //    this.Owner = null;
        //    f.Close();

        //    this.FormBorderStyle = FormBorderStyle.Sizable;
        //    _bFullScreenMode = false;
        //}
        //    }
        //} 
    }
}
