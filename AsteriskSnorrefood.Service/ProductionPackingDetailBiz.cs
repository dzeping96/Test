
using AsteriskSnorrefood.Service.WS_Production_Packing_Detail_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ProductionPackingDetailBiz : BaseService<WS_Production_Packing_Detail_Service.WS_Production_Packing_Detail_Service>
    {
        private WS_Production_Packing_Detail_Service.WS_Production_Packing_Detail_Service svc;
        private const string extension = "Page/WS_Production_Packing_Detail";

        public ProductionPackingDetailBiz(string company)
        {
            svc = GetService(extension, company);
        }


        public void Update(ref WS_Production_Packing_Detail row)
        {
            svc.Update(ref row);
        }

        public ProductionPackingDetailBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public List<WS_Production_Packing_Detail> GetAllScanned(string doc_no)
        {
            List<WS_Production_Packing_Detail_Filter> filters = new List<WS_Production_Packing_Detail_Filter>();
            WS_Production_Packing_Detail_Filter filter = new WS_Production_Packing_Detail_Filter();
            filter.Field = WS_Production_Packing_Detail_Fields.Hand_Over_Doc_No;
            filter.Criteria = doc_no;
            filters.Add(filter);
            filter = new WS_Production_Packing_Detail_Filter();
            filter.Field = WS_Production_Packing_Detail_Fields.Scan_Received_Status;
            filter.Criteria = Scan_Received_Status.Scanned.ToString();
            filters.Add(filter);  
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        }


        public WS_Production_Packing_Detail Get(string doc_no,string carton_no)
        {
            List<WS_Production_Packing_Detail_Filter> filters = new List<WS_Production_Packing_Detail_Filter>();
            WS_Production_Packing_Detail_Filter filter = new WS_Production_Packing_Detail_Filter();
            filter.Field = WS_Production_Packing_Detail_Fields.Hand_Over_Doc_No;
            filter.Criteria = doc_no;
            filters.Add(filter); 
            filter = new WS_Production_Packing_Detail_Filter();
            filter.Field = WS_Production_Packing_Detail_Fields.Nav_Carton_No;
            filter.Criteria = carton_no;
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).FirstOrDefault();
        }
    }
}
