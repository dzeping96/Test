
using AsteriskSnorrefood.Service.WS_Purchase_Line_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PurchaseLineBiz : BaseService<WS_Purchase_Line_Service.WS_Purchase_Line_Service>
    {
        private WS_Purchase_Line_Service.WS_Purchase_Line_Service svc;
        private const string extension = "Page/WS_Purchase_Line";
        public PurchaseLineBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        } 

        public List<WS_Purchase_Line> GetMultiple( string itemno)
        {
            List<WS_Purchase_Line_Filter> filters = new List<WS_Purchase_Line_Filter>();
            WS_Purchase_Line_Filter filter = new WS_Purchase_Line_Filter();
            filter.Field = WS_Purchase_Line_Fields.No;
            filter.Criteria = itemno;
            filters.Add(filter);  
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        }
    }
}
