
using AsteriskSnorrefood.Service.WS_Transfer_Line_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class TransferLineBiz : BaseService<WS_Transfer_Line_Service.WS_Transfer_Line_Service>
    {
        private WS_Transfer_Line_Service.WS_Transfer_Line_Service svc;
        private const string extension = "Page/WS_Transfer_Line";
        public TransferLineBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public TransferLineBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Transfer_Line Get(string doc_no, int doc_line_no)
        { 
            return svc.Read( doc_no, doc_line_no);
        }

        public void Update(ref WS_Transfer_Line row)
        { 
            svc.Update(ref row); 
        }

        public List<WS_Transfer_Line> GetAllFresh(string doc_no)
        {
            List<WS_Transfer_Line_Filter> filters = new List<WS_Transfer_Line_Filter>();
            WS_Transfer_Line_Filter filter = new WS_Transfer_Line_Filter();
            filter.Field = WS_Transfer_Line_Fields.Document_No;
            filter.Criteria = doc_no;
            filters.Add(filter);
            filter = new WS_Transfer_Line_Filter();
            filter.Field = WS_Transfer_Line_Fields.Production_Classification;
            filter.Criteria = Production_Classification.Fresh.ToString();
            filters.Add(filter);

            filter = new WS_Transfer_Line_Filter();
            filter.Field = WS_Transfer_Line_Fields.Action_Required;
            filter.Criteria = "<>" + Action_Required.Prod.ToString();
            filters.Add(filter);

            filter = new WS_Transfer_Line_Filter();
            filter.Field = WS_Transfer_Line_Fields.Item_Picked;
            filter.Criteria = false.ToString();
            filters.Add(filter);

            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        }

        public List<WS_Transfer_Line> GetAll(string doc_no)
        {
            List<WS_Transfer_Line_Filter> filters = new List<WS_Transfer_Line_Filter>();
            WS_Transfer_Line_Filter filter = new WS_Transfer_Line_Filter();
            filter.Field = WS_Transfer_Line_Fields.Document_No;
            filter.Criteria = doc_no;
            filters.Add(filter);
            //filter = new WS_Transfer_Line_Filter();
            //filter.Field = WS_Transfer_Line_Fields.Item_Picked;
            //filter.Criteria = false.ToString();
            //filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        } 
    }
}
