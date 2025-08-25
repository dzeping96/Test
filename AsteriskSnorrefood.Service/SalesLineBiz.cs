
using AsteriskSnorrefood.Service.WS_Sales_Line_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class SalesLineBiz : BaseService<WS_Sales_Line_Service.WS_Sales_Line_Service>
    {
        private WS_Sales_Line_Service.WS_Sales_Line_Service svc;
        private const string extension = "Page/WS_Sales_Line";
        public SalesLineBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public SalesLineBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Sales_Line Get(string doc_type,string doc_no, int doc_line_no)
        { 
            return svc.Read(doc_type, doc_no, doc_line_no);
        }

        public void Update(ref WS_Sales_Line row)
        { 
            svc.Update(ref row); 
        }
          
        public List<WS_Sales_Line> GetAll(string doc_type, string doc_no)
        {
            List<WS_Sales_Line_Filter> filters = new List<WS_Sales_Line_Filter>();
            WS_Sales_Line_Filter filter = new WS_Sales_Line_Filter();
            filter.Field = WS_Sales_Line_Fields.Document_Type;
            filter.Criteria = doc_type;
            filters.Add(filter);
            filter = new WS_Sales_Line_Filter();
            filter.Field = WS_Sales_Line_Fields.Document_No;
            filter.Criteria = doc_no;
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        } 
    }
}
