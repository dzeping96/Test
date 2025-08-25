using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;


namespace AsteriskSnorrefood.Service.WS_PO_Item_To_Receive_Service
{
    public partial class WS_PO_Item_To_Receive
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool IsStandard { get; set; }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string BestBefore { get; set; }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string BinNo { get; set; }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public int NoOfCarton { get; set; }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public decimal CartonWeight { get; set; }
    }
}


namespace AsteriskSnorrefood.Service.WS_StockCount_Entry_Service
{
    public partial class WS_StockCount_Entry
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string Stock_Count_Date_Display
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}", this.Stock_Count_Date);
            }
        }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public int TotalPallet { get; set; }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public int TotalCarton { get; set; }
    }
}

namespace AsteriskSnorrefood.Service.WS_Packing_List_Detail_Service
{
    public partial class WS_Packing_List_Detail
    {
        public bool IsDeleted { get; set; }
        public bool PickByPallet { get; set; }
    }
}



namespace AsteriskSnorrefood.Service.WS_WH_PickList_Service
{
    public partial class WS_WH_Pick_List: ICloneable
    {

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string DocumentType
        {
            get
            {
                return this.Source_Doc_type.ToString();
            }
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string Shipment_Date_Display
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}", this.Shipment_Date);
            }
        }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string OrderNoWithOrderQty
        {
            get
            {
                return string.Format("{0}/{1}/Reqd: {2}{3} {4}", this.Source_Doc_No, this.Source_Line_No, this.Qty_to_Pick, this.ItemUOM, this.Sell_to_Customer_Name);
            }
        }

    }
}
namespace AsteriskSnorrefood.Service.WS_Sales_Header_Service
{
    public partial class WS_Sales_Header
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string DocumentType { get; set; }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string Shipment_Date_Display
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}", this.Shipment_Date);
            }
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ProductClassification { get; set; }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string LineNo { get; set; }
    }
}

namespace AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service
{
    public partial class WS_Item_Ledger_Entry
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public int SourceTableID { get; set; }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ReceiptDate
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}", this.Posting_Date);
            }
        }
    }
}

namespace AsteriskSnorrefood.Service.WS_Sales_Line_Service
{
    public partial class WS_Sales_Line
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ActionRequired
        {
            get
            {
                return this.Action_Required.ToString();
            }
        }
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public decimal RemainingQtyScan
        {
            get
            {
                return this.Quantity-this.Scanned_Qty;
            }
        }

       
    }
}

namespace AsteriskSnorrefood.Service.WS_ItemPickInsert_Service
{
    public partial class WS_ItemPickInsert
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool Deleted { get; set; } 
    }
}

namespace AsteriskSnorrefood.Service.ProductWeightDetailService
{
    public partial class WS_Product_Weight_Detail : INotifyPropertyChanged
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ItemManagmentMode { get; set; }

        private bool _selected;

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool Selected
        {
            get
            {
                return this._selected;
            }
            set
            {
                this._selected = value;
                OnPropertyChanged("CartonImage");
                OnPropertyChanged("Selected");
                OnPropertyChanged("ForegroundColor");
                OnPropertyChanged("BgColor");
            }
        }


        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public Brush ForegroundColor
        {
            get
            {
                if (Selected)
                {
                    return Brushes.Black;
                }
                else
                {
                    return Brushes.Black;
                }

            }
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public Brush BgColor
        {
            get
            {
                if (Selected)
                {
                    return Brushes.Orange;
                }
                else
                {
                    return Brushes.White;
                }

            }
        }

        private decimal _removed_weight;

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public decimal RemovedWeight
        {
            get
            {
                return this._removed_weight;
            }
            set
            {
                this._removed_weight = value;
                OnPropertyChanged("RemovedWeight");
            }
        }


        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string CartonImage
        {
            get
            {
                if (Selected)
                {
                    return "/AsteriskSnorreFood;component/Images/Carton_Selected.png";
                }
                else
                {
                    return "/AsteriskSnorreFood;component/Images/Carton.png";
                }

            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }
        // void RaisePropertyChanged(string fieldName)
        //{
        //    if (PropertyChanged == null) return;
        //    PropertyChanged(this, new PropertyChangedEventArgs(fieldName));
        //}
    }
}


 

namespace AsteriskSnorrefood.Service.WSProductTrayWeightService
{
    public partial class WS_Product_Tray_Weight : INotifyPropertyChanged
    {
        //public event PropertyChangedEventHandler PropertyChanged;
        //protected void OnPropertyChanged(string name)
        //{
        //    PropertyChangedEventHandler handler = PropertyChanged;
        //    if (handler != null)
        //    {
        //        handler(this, new PropertyChangedEventArgs(name));
        //    }
        //}

        public event PropertyChangedEventHandler PropertyChanged;
        void RaisePropertyChanged(string fieldName)
        {
            if (PropertyChanged == null) return;
            PropertyChanged(this, new PropertyChangedEventArgs(fieldName));
        }

        

       [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string ExpiryDate
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}",this.Expiry_Date);
            } 
        }

        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string SourcePO
        { 
            get
            {
                return this.Source_PO_No;
            }
            set
            {
                this.Source_PO_No = value; 
                RaisePropertyChanged("SourcePO");
            }
        }
    }
}

namespace AsteriskSnorrefood.Service.WS_Fresh_Item_Service
{
    public partial class WS_Fresh_Item
    {
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public string Shipment_Date_Display
        {
            get
            {
                return string.Format("{0:dd-MM-yyyy}", this.Shipment_Date);
            }
        }
    }
}
