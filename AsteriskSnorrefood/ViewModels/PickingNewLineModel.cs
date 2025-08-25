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

namespace AsteriskSnorreFood.ViewModels
{
    public class PickingNewLineModel : BaseModel
    { 
        public string LotNo { get; set; }
        public string LaneNo { get; set; }
        public bool IsSave { get; set; }
        public PickingNewLineModel(string _LotNo,string _LaneNo)
        {
            LotNo = _LotNo;
            LaneNo = _LaneNo;
        }
       
    }
}