using AsteriskSnorrefood.Service.ProductWeightDetailService; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ProductWeightDetailBiz : BaseService<ProductWeightDetailService.WS_Product_Weight_Detail_Service>
    {
        private ProductWeightDetailService.WS_Product_Weight_Detail_Service svc;
        private const string extension = "Page/WS_Product_Weight_Detail";
        public ProductWeightDetailBiz(string company)
        {
            svc = GetService(extension, company);
        }

        public ProductWeightDetailBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_Product_Weight_Detail Get(string doc_No,int sales_line_no,int line_no)
        { 
            return svc.Read(Document_Type.SO.ToString(), doc_No, sales_line_no, line_no);
        }

        public void Update(ref WS_Product_Weight_Detail row)
        { 
            svc.Update(ref row); 
        }
        public void Delete(  WS_Product_Weight_Detail row)
        {
            svc.Delete(row.Key); 
        }

        public void InitiateUpdateThread(WS_Product_Weight_Detail modal)
        {
            Thread thread = new Thread(() => Update(ref modal));
            thread.Start();
        }
         
        public void Insert(ref WS_Product_Weight_Detail row)
        {
            //WS_Product_Weight_Detail temp = row;
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_Product_Weight_Detail> row)
        {
            WS_Product_Weight_Detail[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_Product_Weight_Detail> row)
        {
            WS_Product_Weight_Detail[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }

        public List<WS_Product_Weight_Detail> GetMultiple(string order_type,string doc_No, int Document_Line_No,bool completed)
        {
            List<WS_Product_Weight_Detail_Filter> filter = new List<WS_Product_Weight_Detail_Filter>();
            WS_Product_Weight_Detail_Filter filter_field = new WS_Product_Weight_Detail_Filter();
            filter_field.Field = WS_Product_Weight_Detail_Fields.Document_Type;
            filter_field.Criteria = order_type;
            filter.Add(filter_field);

            WS_Product_Weight_Detail_Filter filter_field1 = new WS_Product_Weight_Detail_Filter();
            filter_field1.Field = WS_Product_Weight_Detail_Fields.Document_No;
            filter_field1.Criteria = doc_No;
            filter.Add(filter_field1);

            WS_Product_Weight_Detail_Filter filter_field2 = new WS_Product_Weight_Detail_Filter();
            filter_field2.Field = WS_Product_Weight_Detail_Fields.Document_Line_No;
            filter_field2.Criteria = Document_Line_No.ToString();
            filter.Add(filter_field2);

            filter_field2 = new WS_Product_Weight_Detail_Filter();
            filter_field2.Field = WS_Product_Weight_Detail_Fields.Packing_Completed;
            filter_field2.Criteria = completed.ToString();
            filter.Add(filter_field2);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
