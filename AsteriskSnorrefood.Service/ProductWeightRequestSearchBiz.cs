using AsteriskSnorrefood.Service.WS_Packing_Search_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ProductWeightRequestSearchBiz : BaseService<WS_Packing_Search_Service.WS_Packing_Search_Service>
    {
        private WS_Packing_Search_Service.WS_Packing_Search_Service svc;
        private const string extension = "Page/WS_Packing_Search";
        public ProductWeightRequestSearchBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public ProductWeightRequestSearchBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
       
        public List<WS_Packing_Search> GetCompletedRequest(DateTime Date_Weight)
        {
            List<WS_Packing_Search_Filter> filter = new List<WS_Packing_Search_Filter>();
            WS_Packing_Search_Filter filter_field = new WS_Packing_Search_Filter(); 
            filter_field = new WS_Packing_Search_Filter();
            filter_field.Field = WS_Packing_Search_Fields.Weight_Action;
            filter_field.Criteria = Weight_Action.Add.ToString();
            filter.Add(filter_field);

            string  date= Date_Weight.Date.ToString("MM/dd/yy"); 
            filter_field = new WS_Packing_Search_Filter();
            filter_field.Field = WS_Packing_Search_Fields.Date_Weight;
            filter_field.Criteria = date;
            filter.Add(filter_field); 

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
         
    }
}
