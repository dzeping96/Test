using System;
using System.Configuration;
using System.IO;
using System.IO.Ports;
using System.Reflection;

namespace AsteriskSnorreFood 
{
   

    public static class Global
    { 
        public static string LoggedInEmployee { get; set; }
        public static string LoggedInPassword { get; set; }
        public static DateTime LoggedInTime { get; set; }
        public static SerialPort CurrentPort { get; set; }
        //public static ProductionStage CurrentStation {
        //    get {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["ProductionStage"] ?? "";
        //        if (!string.IsNullOrEmpty(result))
        //        {
        //            ProductionStage stage = (ProductionStage)Enum.Parse(typeof(ProductionStage), result);
        //            return stage;
        //        }
        //        return ProductionStage.PickupProduction;
        //    }
        //}
        public static ProductionStage CurrentStation { get; set; }

        public static string CurrentStationDisplay
        {
            get
            {

                // string result = CurrentStation.ToString();
                //if (!string.IsNullOrEmpty(result))
                //{
                //    string output = ""; 
                //    foreach (char letter in result)
                //    {
                //        if (Char.IsUpper(letter) && output.Length > 0)
                //            output += " " + letter;
                //        else
                //            output += letter;
                //    }
                //    result = output;
                //} 
                //string result = "";
                //if (CurrentStation == ProductionStage.Packing) {
                //    result = Station1;
                //}
                //if (CurrentStation == ProductionStage.Repack)
                //{
                //    result = Station2;
                //}
                //if (CurrentStation == ProductionStage.FreshItem)
                //{
                //    result = Station3;
                //}
                //if (CurrentStation == ProductionStage.RawMaterial)
                //{
                //    result = Station4;
                //}
                //if (CurrentStation == ProductionStage.DirectDelivery)
                //{
                //    result = Station5;
                //}
                return StationName;
            }
        }

        

    public static string SerialPortName
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["ComPortName"] ?? ""; 
                return result;
            }
        }

        public static string PrinterName
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["PrinterName"] ?? "";
                return result;
            }
        }

        public static string NAV_Company
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_Company"] ?? "";
                return result;
            }
        } 

        public static string MessagingHost
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["MessagingHost"] ?? "";
                return result;
            }
        }

        public static string StationName
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string station =  ((ProductionStage)Global.CurrentStation).ToString();
                string result = appSettings[station] ?? "";
                return result;
            }
        }

        //public static string Station1
        //{
        //    get
        //    {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["Packing"] ?? "";
        //        return result;
        //    }
        //}

        //public static string Station2
        //{
        //    get
        //    {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["Repack"] ?? "";
        //        return result;
        //    }
        //}

        //public static string Station3
        //{
        //    get
        //    {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["FreshItem"] ?? "";
        //        return result;
        //    }
        //}

        //public static string Station4
        //{
        //    get
        //    {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["RawMaterial"] ?? "";
        //        return result;
        //    }
        //}
        //public static string Station5
        //{
        //    get
        //    {
        //        var appSettings = ConfigurationManager.AppSettings;
        //        string result = appSettings["DirectDelivery"] ?? "";
        //        return result;
        //    }
        //}
        public static string NavUserID
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_UserID"] ?? "";
                return result;
            }
        }
        public static string NavUserPassword
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_Password"] ?? "";
                return result;
            }
        }

        public static short FreshItemCartonLabelCopies
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["FreshItemCartonLabelCopies"] ?? "1";
                return Convert.ToInt16(result);
            }
        }

        public static short RawMaterialCartonLabelCopies
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["RawMaterialCartonLabelCopies"] ?? "1";
                return Convert.ToInt16(result);
            }
        }

        public static short DirectDeliveryCartonLabelCopies
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["DirectDeliveryCartonLabelCopies"] ?? "1";
                return Convert.ToInt16(result);
            }
        }
        public static short PackingCartonLabelCopies
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["PackingCartonLabelCopies"] ?? "1";
                return Convert.ToInt16(result);
            }
        }

        public static short RePackingCartonLabelCopies
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["RePackingCartonLabelCopies"] ?? "1";
                return Convert.ToInt16(result);
            }
        }

        public static short FreshItemBestBefore
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["FreshItemBestBefore"] ?? "0";
                return Convert.ToInt16(result);
            }
        }
        public static short RawMaterialBestBefore
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["RawMaterialBestBefore"] ?? "0";
                return Convert.ToInt16(result);
            }
        }
        public static short DirectDeliveryBestBefore
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["DirectDeliveryBestBefore"] ?? "0";
                return Convert.ToInt16(result);
            }
        }
        public static short PackingBestBefore
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["PackingBestBefore"] ?? "0";
                return Convert.ToInt16(result);
            }
        }
        public static DateTime GetLinkerTime(this Assembly assembly, TimeZoneInfo target = null)
        {
            var filePath = assembly.Location;
            const int c_PeHeaderOffset = 60;
            const int c_LinkerTimestampOffset = 8;

            var buffer = new byte[2048];

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                stream.Read(buffer, 0, 2048);

            var offset = BitConverter.ToInt32(buffer, c_PeHeaderOffset);
            var secondsSince1970 = BitConverter.ToInt32(buffer, offset + c_LinkerTimestampOffset);
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var linkTimeUtc = epoch.AddSeconds(secondsSince1970);

            var tz = target ?? TimeZoneInfo.Local;
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(linkTimeUtc, tz);

            return localTime;
        }
    }

   
    public enum ProductionStage
    {
        // Warehouse=0,
        //Production=1, 
        Packing = 1,
        Repack = 2,
        FreshItem = 3,
        RawMaterial = 4,
        DirectDelivery=5,
        Picking = 6,
        SalesOrder=7,
        Online = 8
    };
}
