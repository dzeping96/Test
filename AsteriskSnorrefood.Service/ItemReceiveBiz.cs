
using AsteriskSnorrefood.Service.WS_PO_Item_To_Receive_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ItemReceiveBiz : BaseService<WS_PO_Item_To_Receive_Service.WS_PO_Item_To_Receive_Service>
    {
        private WS_PO_Item_To_Receive_Service.WS_PO_Item_To_Receive_Service svc;
        private const string extension = "Page/WS_PO_Item_To_Receive";
        public ItemReceiveBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        } 

        public List<WS_PO_Item_To_Receive> GetMultiple( string doc_type,string doc_no)
        {
            List<WS_PO_Item_To_Receive_Filter> filter = new List<WS_PO_Item_To_Receive_Filter>();
            WS_PO_Item_To_Receive_Filter filter_field = new WS_PO_Item_To_Receive_Filter();
            filter_field.Field = WS_PO_Item_To_Receive_Fields.Document_No;
            filter_field.Criteria = doc_no;
            filter.Add(filter_field);

            filter_field = new WS_PO_Item_To_Receive_Filter();
            filter_field.Field = WS_PO_Item_To_Receive_Fields.Document_Type;
            filter_field.Criteria = doc_type;
            filter.Add(filter_field);

            filter_field = new WS_PO_Item_To_Receive_Filter();
            filter_field.Field = WS_PO_Item_To_Receive_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current_Detail.ToString();
            filter.Add(filter_field);
            
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
