
using AsteriskSnorrefood.Service.WS_Pallet_Status_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PalletStatusBiz : BaseService<WS_Pallet_Status_Service.WS_Pallet_Status_Service>
    {
        private WS_Pallet_Status_Service.WS_Pallet_Status_Service svc;
        private const string extension = "Page/WS_Pallet_Status";
        public PalletStatusBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public  WS_Pallet_Status GetPallet (string pallet_no)
        { 
            return svc.Read(pallet_no);
        }

        public List<WS_Pallet_Status> GetPalletStatusByLaneNo(string wh_lane)
        {
            List<WS_Pallet_Status_Filter> filter = new List<WS_Pallet_Status_Filter>();
            WS_Pallet_Status_Filter filter_field = new WS_Pallet_Status_Filter();
            filter_field.Field = WS_Pallet_Status_Fields.Wh_Lane_No;
            filter_field.Criteria = wh_lane;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
        public List<WS_Pallet_Status> GetPalletStatusByPeriod(string period)
        {
            List<WS_Pallet_Status_Filter> filter = new List<WS_Pallet_Status_Filter>();
            WS_Pallet_Status_Filter filter_field = new WS_Pallet_Status_Filter();
            filter_field.Field = WS_Pallet_Status_Fields.Cycle_Count_Stock_Take_Period;
            filter_field.Criteria = period;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
