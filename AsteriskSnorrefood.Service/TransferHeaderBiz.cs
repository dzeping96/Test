
using AsteriskSnorrefood.Service.WS_Transfer_Order_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class TransferHeaderBiz : BaseService<WS_Transfer_Order_Service.WS_Transfer_Order_Service>
    {
        private WS_Transfer_Order_Service.WS_Transfer_Order_Service svc;
        private const string extension = "Page/WS_Transfer_Order";
        public TransferHeaderBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public TransferHeaderBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Transfer_Order Get(string doc_no)
        { 
            return svc.Read(doc_no);
        }

        public void Update(ref WS_Transfer_Order row)
        { 
            svc.Update(ref row); 
        }
          
        public List<WS_Transfer_Order> GetAll(string shipment_date)
        {
            List<WS_Transfer_Order_Filter> filters = new List<WS_Transfer_Order_Filter>();
            WS_Transfer_Order_Filter filter = new WS_Transfer_Order_Filter();
            filter.Field = WS_Transfer_Order_Fields.Shipment_Date;
            filter.Criteria =">=" + shipment_date;
            filters.Add(filter);
            filter = new WS_Transfer_Order_Filter();
            filter.Field = WS_Transfer_Order_Fields.Picking_Status;
            filter.Criteria = Picking_Status.PLCreated.ToString();
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        } 
    }
}
