
using AsteriskSnorrefood.Service.WS_Pallet_Detail_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PalletDetailBiz : BaseService<WS_Pallet_Detail_Service.WS_Pallet_Detail_Service>
    {
        private WS_Pallet_Detail_Service.WS_Pallet_Detail_Service svc;
        private const string extension = "Page/WS_Pallet_Detail";
        public PalletDetailBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public List<WS_Pallet_Detail> GetPalletDetailByPalletNo(string pallet_no)
        {
            List<WS_Pallet_Detail_Filter> filter = new List<WS_Pallet_Detail_Filter>();
            WS_Pallet_Detail_Filter filter_field = new WS_Pallet_Detail_Filter();
            filter_field.Field = WS_Pallet_Detail_Fields.Nav_Pallet_No;
            filter_field.Criteria = pallet_no;
            filter.Add(filter_field);
            var rows = svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
            return rows.Where(r => r.Transaction_Qty > 0).ToList();
        }

        public  WS_Pallet_Detail  GetPallet(string cartonno)
        {
            List<WS_Pallet_Detail_Filter> filter = new List<WS_Pallet_Detail_Filter>();
            WS_Pallet_Detail_Filter filter_field = new WS_Pallet_Detail_Filter(); 
            filter_field.Field = WS_Pallet_Detail_Fields.Nav_Carton_No;
            filter_field.Criteria = cartonno;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }

        public List<WS_Pallet_Detail> GetPalletDetailByLaneNo(string wh_lane)
        {
            List<WS_Pallet_Detail_Filter> filter = new List<WS_Pallet_Detail_Filter>();
            WS_Pallet_Detail_Filter filter_field = new WS_Pallet_Detail_Filter();
            filter_field.Field = WS_Pallet_Detail_Fields.Wh_Lane_No;
            filter_field.Criteria = wh_lane;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Pallet_Detail> GetPalletDetailByPeriod(string period)
        {
            List<WS_Pallet_Detail_Filter> filter = new List<WS_Pallet_Detail_Filter>();
            WS_Pallet_Detail_Filter filter_field = new WS_Pallet_Detail_Filter();
            filter_field.Field = WS_Pallet_Detail_Fields.Cycle_Count_Stock_Take_Period;
            filter_field.Criteria = period;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
        
    }
}
