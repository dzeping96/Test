using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsteriskSnorreFood
{
    public class SalesOrderLine : INotifyPropertyChanged
    {
        bool stationCompleted;
        decimal warehouseIssuedQty; 
        public string DocNo { get; set; }
        public string CustomerType { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string BranchLocation { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryZone { get; set; } 
        public string LineNo { get; set; }
        public decimal Qty { get; set; }
        public decimal ActualQty { get; set; }
        public string ItemCode { get; set; }
        public string BarCode { get; set; }
        public string ItemDescription { get; set; }
        public string Instruction { get; set; }
        public string Uom { get; set; }
        public decimal StorageTemperature { get; set; }
        public int TotalPack { get; set; }
        public string ItemDescriptionQty
        {
            get { return string.Format("{0} / {1}{2}", ItemDescription, Qty, Uom); }
        }
         
        public bool StationCompleted
        {
            get { return stationCompleted; }
            set
            {
                if (stationCompleted == value) return;
                stationCompleted = value;
                RaisePropertyChanged("StationCompleted");
                RaisePropertyChanged("BackgroundImage");
            }
        } 
        public decimal WarehouseIssuedQty
        {
            get { return warehouseIssuedQty; }
            set
            {
                if (warehouseIssuedQty == value) return;
                warehouseIssuedQty = value;
                RaisePropertyChanged("WarehouseIssuedQty");
            }
        }

       
        public string BackgroundImage
        {  
            get
            {
                if (this.StationCompleted) return "/AsteriskSnorreFood;component/Images/Checked.png";
                else return null;
            }
        }


        public string WorkOrderNo {
            get {
                return string.Format("{0}/{1}", DocNo, LineNo);
            }
        }

        public string WorkOrderNoWithOrderQty
        {
            get
            {
                return string.Format("{0}/{1} - {2}{3}", DocNo, LineNo, Qty, Uom);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void RaisePropertyChanged(string fieldName)
        {
            if (PropertyChanged == null) return;
            PropertyChanged(this, new PropertyChangedEventArgs(fieldName));
        }

    }
}
