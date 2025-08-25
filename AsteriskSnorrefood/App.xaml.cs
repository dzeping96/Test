using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using DevExpress.Xpf.Core;
using System.Threading;
using System.IO.Ports;

namespace AsteriskSnorreFood
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    /// 



    public partial class App : Application
    {
        private static Mutex _mutex = null;
        const string appName = "AsteriskSnorreFood";


        /// <summary>
        /// Application Entry Point.
        /// </summary>
        //[STAThread]
        //public static void Main()
        //{
        //    AsteriskSnorreFood.App app = new AsteriskSnorreFood.App();
        //    app.InitializeComponent();
        //    app.Run();
        //}

        //void App_Startup(object sender, StartupEventArgs e)
        //{


        //    base.OnStartup(e);
        //}


        private void Application_Exit(object sender, ExitEventArgs e)
        {
            if (Global.CurrentPort != null) {
                if (Global.CurrentPort.IsOpen)
                {
                    Global.CurrentPort.Close();
                    Global.CurrentPort.Dispose();
                }
            } 
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        { 
          
            //DevExpress.Xpf.Core.ApplicationThemeHelper.UpdateApplicationThemeName();
            //DevExpress.Xpf.Core.DXGridDataController.DisableThreadingProblemsDetection = true;

            //Theme theme = new Theme("SnorreFood", "DevExpress.Xpf.Themes.SnorreFood.v15.2");
            //theme.AssemblyName = "DevExpress.Xpf.Themes.SnorreFood.v15.2";
            //Theme.RegisterTheme(theme);
            //ThemeManager.SetTheme(this, theme);
            var theme = new Theme("SnorreFood", "DevExpress.Xpf.Themes.SnorreFood.v15.2");
            theme.AssemblyName = "DevExpress.Xpf.Themes.SnorreFood.v15.2";
            Theme.RegisterTheme(theme);
            ThemeManager.ApplicationThemeName = "SnorreFood";
            DevExpress.Xpf.Core.ApplicationThemeHelper.UpdateApplicationThemeName(); 
            bool createdNew;
            _mutex = new Mutex(true, appName, out createdNew);
            if (!createdNew)
            {
                DXMessageBox.Show("Application is already running!");
                Application.Current.Shutdown();
            }
            DXSplashScreen.Show<SplashScreenView>(); 
            int number = 0;
            if (e.Args.Length == 1)
            {
                bool isNumber = Int32.TryParse(e.Args[0], out number);
                if (!isNumber)
                {
                    CloseSplashWindow();
                    DXMessageBox.Show("Please specify the valid module no. in command line arguments! (1-Production, 2-Delivery, 3-Fresh Item, 4-Raw material)");
                    Application.Current.Shutdown();
                }
                else
                {
                    if (number > 7 || number < 1)
                    {
                        CloseSplashWindow();
                        DXMessageBox.Show("Please specify the valid module no. in command line arguments! (1-Production, 2-Delivery, 3-Fresh Item, 4-Raw material)");
                        Application.Current.Shutdown();
                    }
                }
            }
            else
            {
                CloseSplashWindow();
                DXMessageBox.Show("Please specify the module no. in command line arguments!");
                Application.Current.Shutdown();
            }
            Global.CurrentStation = (ProductionStage)number; 
         
        }

        private void CloseSplashWindow()
        {
            if (DXSplashScreen.IsActive)
                DXSplashScreen.Close();
        }



    }
}
