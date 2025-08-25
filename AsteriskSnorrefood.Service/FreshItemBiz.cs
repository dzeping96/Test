
using AsteriskSnorrefood.Service.WS_Fresh_Item_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class FreshItemBiz : BaseService<WS_Fresh_Item_Service.WS_Fresh_Item_Service>
    {
        private WS_Fresh_Item_Service.WS_Fresh_Item_Service svc;
        private const string extension = "Page/WS_Fresh_Item";
        public FreshItemBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public FreshItemBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Fresh_Item Get(string doc_type, string doc_no, int doc_line_no)
        {
            return svc.Read(doc_type, doc_no, doc_line_no);
        }

        //public void Update(ref WS_Fresh_Item row)
        //{ 
        //    svc.Update(ref row); 
        //}  
        public List<WS_Fresh_Item> GetAllFreshItem(bool processing_required)
        {
            List<WS_Fresh_Item_Filter> filter = new List<WS_Fresh_Item_Filter>();
            WS_Fresh_Item_Filter filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Fulfilment_Mode;
            filter_field.Criteria = Fulfilment_Mode.ExStock.ToString();
            filter.Add(filter_field);
            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Processing_Required;
            filter_field.Criteria = processing_required.ToString()  ;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Fresh_Item> GetAllFreshItem(bool processing_required,string docno)
        {
            List<WS_Fresh_Item_Filter> filter = new List<WS_Fresh_Item_Filter>();
            WS_Fresh_Item_Filter filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Fulfilment_Mode;
            filter_field.Criteria = Fulfilment_Mode.ExStock.ToString();
            filter.Add(filter_field);
            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Processing_Required;
            filter_field.Criteria = processing_required.ToString();
            filter.Add(filter_field);
            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Document_No;
            filter_field.Criteria = docno;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Fresh_Item> GetAllRMItem()
        {
            List<WS_Fresh_Item_Filter> filter = new List<WS_Fresh_Item_Filter>();
            WS_Fresh_Item_Filter filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Fulfilment_Mode;
            filter_field.Criteria = Fulfilment_Mode.ProcessFrmRM.ToString();
            filter.Add(filter_field);

            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Processing_Required;
            filter_field.Criteria = true.ToString();
            filter.Add(filter_field);

            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.RM_Item_Code;
            filter_field.Criteria = "<>''";
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Fresh_Item> GetAllRMDetail(int portion_no,DateTime shipment)
        {
            List<WS_Fresh_Item_Filter> filter = new List<WS_Fresh_Item_Filter>();
            WS_Fresh_Item_Filter filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Fulfilment_Mode;
            filter_field.Criteria = Fulfilment_Mode.ProcessFrmRM.ToString();
            filter.Add(filter_field);

            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Portion_Order_inital_WO_No;
            filter_field.Criteria = portion_no.ToString();
            filter.Add(filter_field); 

            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Processing_Required;
            filter_field.Criteria = true.ToString();
            filter.Add(filter_field);

            filter_field = new WS_Fresh_Item_Filter();
            filter_field.Field = WS_Fresh_Item_Fields.Shipment_Date;
            filter_field.Criteria = shipment.ToString("MM/dd/yy").ToString();
            filter.Add(filter_field);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
