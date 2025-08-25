
using AsteriskSnorrefood.Service.WS_PO_Pallet_Master_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PalletMasterBiz : BaseService<WS_PO_Pallet_Master_Service.WS_PO_Pallet_Master_Service>
    {
        private WS_PO_Pallet_Master_Service.WS_PO_Pallet_Master_Service svc;
        private const string extension = "Page/WS_PO_Pallet_Master";
        public PalletMasterBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        } 

        public List<WS_PO_Pallet_Master> GetMultiple(string doc_type, string po_no)
        {
            List<WS_PO_Pallet_Master_Filter> filter = new List<WS_PO_Pallet_Master_Filter>();
            WS_PO_Pallet_Master_Filter filter_field = new WS_PO_Pallet_Master_Filter();
            filter_field.Field = WS_PO_Pallet_Master_Fields.Document_Type;
            filter_field.Criteria = doc_type;  
            filter.Add(filter_field);
            filter_field = new WS_PO_Pallet_Master_Filter();
            filter_field.Field = WS_PO_Pallet_Master_Fields.PO_No;
            filter_field.Criteria = po_no;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
