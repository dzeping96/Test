using System;
using DevExpress.Mvvm;
using System.Collections.ObjectModel;
using AsteriskSnorrefood.Service;
using System.Windows.Input;
using DevExpress.Xpf.Core;
using System.Linq;
using netoaster;
using System.IO.Ports;
using System.Threading;
using System.Text.RegularExpressions;
using System.Windows;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WSProductTrayWeightService;
using DevExpress.XtraReports.UI;
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service;

namespace AsteriskSnorreFood.ViewModels
{
    public class LookupItemBalanceModel : BaseModel
    {
        public string ItemNo { get; set; } 

        private ItemLedgerEntryBiz ObjLedger { get; set; }
        private PurchaseLineBiz ObjPurchaseLine { get; set; }

        public ObservableCollection<WS_Item_Ledger_Entry> Lines { get; set; }
        public  WS_Item_Ledger_Entry SelectedDetail { get; set; } 

        public LookupItemBalanceModel(string itemno)
        { 
            ItemNo = itemno; 
            ObjLedger = new ItemLedgerEntryBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            ObjPurchaseLine = new PurchaseLineBiz(CompanyName, Global.LoggedInEmployee, Global.LoggedInPassword);
            Lines = new ObservableCollection<WS_Item_Ledger_Entry>();
            BindGrid();
        }
         
        private void BindGrid()
        {
            var ledger = ObjLedger.GetMultiple(ItemNo);
            foreach (var item in ledger)
            {
                item.SourceTableID = 32;
            }
            var pl = ObjPurchaseLine.GetMultiple(ItemNo);
            foreach (var item in pl)
            {
                WS_Item_Ledger_Entry row = new WS_Item_Ledger_Entry()
                {
                    Item_No = item.No,
                    Posting_Date = item.Expected_Receipt_Date,
                    PO_No = item.Document_No,
                    Qty = item.Qty,
                    SourceTableID = 39,
                    Source_No = item.Buy_from_Vendor_No,
                    VendorName = item.VendorName, 
                };
                ledger.Add(row);
            }
            Lines = new ObservableCollection<WS_Item_Ledger_Entry>(ledger); 
            RaisePropertyChanged("Lines");
        }
    }
}