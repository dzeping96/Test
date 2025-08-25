
using AsteriskSnorrefood.Service.WS_Sales_Header_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class SalesHeaderBiz : BaseService<WS_Sales_Header_Service.WS_Sales_Header_Service>
    {
        private WS_Sales_Header_Service.WS_Sales_Header_Service svc;
        private const string extension = "Page/WS_Sales_Header";
        public SalesHeaderBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public SalesHeaderBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Sales_Header Get(string doc_type,string doc_no)
        { 
            return svc.Read(doc_no);
        }

        public void Update(ref WS_Sales_Header row)
        { 
            svc.Update(ref row); 
        }

        public List<WS_Sales_Header> GetAllOnline(string shipment_date)
        {
            List<WS_Sales_Header_Filter> filters = new List<WS_Sales_Header_Filter>();
            WS_Sales_Header_Filter filter = new WS_Sales_Header_Filter();
            filter.Field = WS_Sales_Header_Fields.Shipment_Date;
            filter.Criteria = "<" + shipment_date;
            filters.Add(filter);
            filter = new WS_Sales_Header_Filter();
            filter.Field = WS_Sales_Header_Fields.Order_Processing_Status;
            filter.Criteria = "NA";
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        }

        public List<WS_Sales_Header> GetAllByShippingDate(string shipment_date)
        {
            List<WS_Sales_Header_Filter> filters = new List<WS_Sales_Header_Filter>();
            WS_Sales_Header_Filter filter = new WS_Sales_Header_Filter();
            filter.Field = WS_Sales_Header_Fields.Shipment_Date;
            filter.Criteria =">=" + shipment_date;
            filters.Add(filter);
            filter = new WS_Sales_Header_Filter();
            filter.Field = WS_Sales_Header_Fields.Order_Processing_Status;
            filter.Criteria = "NA";
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        } 
    }
}
