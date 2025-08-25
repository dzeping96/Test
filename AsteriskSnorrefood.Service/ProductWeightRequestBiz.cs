using AsteriskSnorrefood.Service.ProducWeightRequestService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ProductWeightRequestBiz : BaseService<ProducWeightRequestService.WS_Product_Wt_Request_Service>
    {
        private ProducWeightRequestService.WS_Product_Wt_Request_Service svc;
        private const string extension = "Page/WS_Product_Wt_Request";
        public ProductWeightRequestBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public ProductWeightRequestBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
        public WS_Product_Wt_Request Get(string doc_type,string doc_no, int doc_line_no)
        { 
            return svc.Read(doc_type, doc_no, doc_line_no);
        }

        public void Update(ref WS_Product_Wt_Request row)
        { 
            svc.Update(ref row);
             
        }
        public void Delete(WS_Product_Wt_Request row)
        {
            svc.Delete(row.Key); 
        }

        public void InitiateUpdateThread(WS_Product_Wt_Request modal)
        {
            Thread thread = new Thread(() => Update(ref modal));
            thread.Start();
        }
         
        public void Insert(ref WS_Product_Wt_Request row)
        {
            //WS_Product_Weight_Detail temp = row;
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_Product_Wt_Request> row)
        {
            WS_Product_Wt_Request[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_Product_Wt_Request> row)
        {
            WS_Product_Wt_Request[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }


        public List<WS_Product_Wt_Request> GetPendingProduction()
        {
            List<WS_Product_Wt_Request_Filter> filter = new List<WS_Product_Wt_Request_Filter>();
            WS_Product_Wt_Request_Filter filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Weighting_Status;
            filter_field.Criteria = Weighting_Status.Pending.ToString();
            filter.Add(filter_field);
             
            WS_Product_Wt_Request_Filter filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Weight_Action;
            filter_field1.Criteria = Weight_Action.Add.ToString();
            filter.Add(filter_field1);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Product_Wt_Request> GetCompletedRequest(DateTime Date_Weight)
        {
            List<WS_Product_Wt_Request_Filter> filter = new List<WS_Product_Wt_Request_Filter>();
            WS_Product_Wt_Request_Filter filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Weighting_Status;
            filter_field.Criteria = Weighting_Status.WeightConfirmed.ToString() + "|" + Weighting_Status.Updated.ToString();
            filter.Add(filter_field);

            filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Weight_Action;
            filter_field.Criteria = Weight_Action.Add.ToString();
            filter.Add(filter_field);

            string  date= Date_Weight.Date.ToString("MM/dd/yy");

            filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Date_Weight;
            filter_field.Criteria = date;
            filter.Add(filter_field); 

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Product_Wt_Request> GetPendingDelivery(string doctype,string docno,string line_no)
        {
            List<WS_Product_Wt_Request_Filter> filter = new List<WS_Product_Wt_Request_Filter>();
            WS_Product_Wt_Request_Filter filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Weighting_Status;
            filter_field.Criteria = Weighting_Status.Pending.ToString();
            filter.Add(filter_field);

            WS_Product_Wt_Request_Filter filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Weight_Action;
            filter_field1.Criteria =Weight_Action.Remove.ToString();
            filter.Add(filter_field1);

            filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Document_Type;
            filter_field1.Criteria = doctype;
            filter.Add(filter_field1);

            filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Document_No;
            filter_field1.Criteria = docno;
            filter.Add(filter_field1);

            filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Document_Line_No;
            filter_field1.Criteria = line_no;
            filter.Add(filter_field1);
             

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_Product_Wt_Request> GetPendingDelivery()
        {
            List<WS_Product_Wt_Request_Filter> filter = new List<WS_Product_Wt_Request_Filter>();
            WS_Product_Wt_Request_Filter filter_field = new WS_Product_Wt_Request_Filter();
            filter_field.Field = WS_Product_Wt_Request_Fields.Weighting_Status;
            filter_field.Criteria = Weighting_Status.Pending.ToString();
            filter.Add(filter_field);

            WS_Product_Wt_Request_Filter filter_field1 = new WS_Product_Wt_Request_Filter();
            filter_field1.Field = WS_Product_Wt_Request_Fields.Weight_Action;
            filter_field1.Criteria = Weight_Action.Remove.ToString();
            filter.Add(filter_field1); 

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

    }
}
