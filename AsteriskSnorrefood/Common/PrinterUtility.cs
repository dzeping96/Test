using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace AsteriskSnorreFood
{
    public static class PrinterUtility
    {

        public static bool CheckPrinterAvailable(string printer_name)
        {
            bool ret_val = false;
            ManagementScope scope = new ManagementScope(@"\root\cimv2");
            scope.Connect();
            ManagementObjectSearcher searcher = new
             ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            string printerName = "";
            foreach (ManagementObject printer in searcher.Get())
            { 
                printerName = printer["Name"].ToString().ToLower(); 
                if (printerName.ToLower().Equals(printer_name.ToLower()))
                {
                    ret_val = IsOnline(printer);
                }
            }
            return ret_val;
        }

        public static bool IsOnline(ManagementBaseObject printer)
        {
            var status = printer["PrinterStatus"];
            var workOffline = (bool)printer["WorkOffline"];
            if (workOffline) return false;

            int statusAsInteger = Int32.Parse(status.ToString());
            switch (statusAsInteger)
            {
                case 3: //Idle
                case 4: //Printing
                case 5: //Warming up
                case 6: //Stopped printing
                    return true;
                default:
                    return false;
            }
        }
         
    }
}
