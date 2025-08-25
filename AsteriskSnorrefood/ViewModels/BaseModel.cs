using DevExpress.Mvvm;

using netoaster;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace AsteriskSnorreFood.ViewModels
{
    public class BaseModel : NavigationViewModelBase
    {
        public string TimeNow { get; set; }
        public string UserInfo { get; set; }
        public string CurrentStation { get; set; }
        public MainWindowViewModel ParentModel { get; set; }
        //SignalR
        public System.Threading.Thread Thread { get; set; }
        public string Host { get; set; }
        //public IHubProxy Proxy { get; set; }
        //public HubConnection Connection { get; set; } 
        public bool Active { get; set; }
        //SignalR
        public virtual bool IsLoading { get; set; }

        System.Windows.Threading.DispatcherTimer Timer = new System.Windows.Threading.DispatcherTimer();

        private readonly ISplashScreenService Wait;
         
        public BaseModel()
        {
            Host = Global.MessagingHost;
            UserInfo = "User : " + Global.LoggedInEmployee;
            CurrentStation = "Station : " + Global.CurrentStationDisplay.ToString();
            Timer.Tick += new EventHandler(Timer_Click);
            Timer.Interval = new TimeSpan(0, 0, 1);
            Timer.Start();
            Wait =  ServiceContainer.GetService<ISplashScreenService>("WaitIndicatorService");
            //LoadMessagingServer();
        }

        protected void OnIsLoadingChanged()
        {
            if (IsLoading)
                Wait.ShowSplashScreen();
            else
                Wait.HideSplashScreen();
        }

        private string searchText;
        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value;
                RaisePropertyChanged("SearchText");  
            }
        }
         
        private DateTime expiryDate;
        public DateTime ExpiryDate
        {
            get { return expiryDate; }
            set
            {
                expiryDate = value;
                RaisePropertyChanged("ExpiryDate");
            }
        }

        private void Timer_Click(object sender, EventArgs e)
        {
            DateTime d;
            d = DateTime.Now;
            TimeNow = string.Format("{0:dddd, MMMM d, yyyy  HH:mm:ss tt}", DateTime.Now);
            RaisePropertyChanged("TimeNow");
        }

        public string CompanyName
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_Company"] ?? "";
                if (!string.IsNullOrEmpty(result))
                {
                    return result;
                }
                return null;
            }
        }



        public bool CheckPrinterOnline(string printer_name)
        {
            bool online = false;
            // Set management scope
            ManagementScope scope = new ManagementScope(@"\root\cimv2");
            scope.Connect(); 
            // Select Printers from WMI Object Collections
            ManagementObjectSearcher searcher = new
             ManagementObjectSearcher("SELECT * FROM Win32_Printer"); 
            string printerName = "";
            foreach (ManagementObject printer in searcher.Get())
            {
                printerName = printer["Name"].ToString().ToLower();
                if (printerName.Equals(printer_name))
                {
                    Console.WriteLine("Printer = " + printer["Name"]);
                    if (printer["WorkOffline"].ToString().ToLower().Equals("true"))
                    {

                        online= false;
                    }
                    else
                    {
                        online= true;
                    }
                } 
            }
            return online;
        }

        //public async Task SendMessage(string message)
        //{
        //    await Proxy.Invoke("Addmessage", (int)Global.CurrentStation + 1, message);
        //}

        //private async void LoadMessagingServer()
        //{
        //    try
        //    {
        //        Active = true;
        //        Thread = new System.Threading.Thread(() =>
        //        {
        //            Connection = new HubConnection(Host);
        //            Proxy = Connection.CreateHubProxy("ChatHub");
        //            Proxy.On<string, string>("addmessage", (name, message) => OnSendData());
        //            Connection.Start();
        //            while (Active)
        //            {
        //                System.Threading.Thread.Sleep(10);
        //            }
        //        })
        //        { IsBackground = true };
        //        Thread.Start();
        //    }
        //    catch (Exception ex) { 
        //        ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position: ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0);
        //    }

        //}

        private void OnSendData()
        { 
        }
    }
}
