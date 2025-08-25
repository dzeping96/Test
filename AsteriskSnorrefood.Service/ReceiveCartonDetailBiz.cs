
using AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ReceiveCartonDetailBiz : BaseService<WS_PO_Carton_Detail_Service.WS_PO_Carton_Detail_Service>
    {
        private WS_PO_Carton_Detail_Service.WS_PO_Carton_Detail_Service svc;
        private const string extension = "Page/WS_PO_Carton_Detail";
        public ReceiveCartonDetailBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_PO_Carton_Detail Get(string pallet_no,string carton_no)
        {
           return svc.Read(pallet_no, carton_no); 
        }


        public void Update(ref WS_PO_Carton_Detail row)
        {
            svc.Update(ref row);

        }
        public void Delete(WS_PO_Carton_Detail row)
        {
            svc.Delete(row.Key);
        }
        public void Insert(ref WS_PO_Carton_Detail row)
        {
            svc.Create(ref row);
        }

       
        public void InsertMultiple(ref List<WS_PO_Carton_Detail> row)
        {
            WS_PO_Carton_Detail[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }
        public List<WS_PO_Carton_Detail> GetMultiple(string doctype,string pono, string itemno,string product_pallet,string nav_pallet)
        {

            List<WS_PO_Carton_Detail_Filter> filter = new List<WS_PO_Carton_Detail_Filter>();
            WS_PO_Carton_Detail_Filter filter_field = new WS_PO_Carton_Detail_Filter();
            filter_field.Field = WS_PO_Carton_Detail_Fields.Document_Type;
            filter_field.Criteria = doctype;
            filter.Add(filter_field);
             
            filter_field = new WS_PO_Carton_Detail_Filter();
            filter_field.Field = WS_PO_Carton_Detail_Fields.PO_No;
            filter_field.Criteria = pono;
            filter.Add(filter_field);
            
            filter_field = new WS_PO_Carton_Detail_Filter();
            filter_field.Field = WS_PO_Carton_Detail_Fields.Item_No;
            filter_field.Criteria = itemno;
            filter.Add(filter_field);

            filter_field = new WS_PO_Carton_Detail_Filter();
            filter_field.Field = WS_PO_Carton_Detail_Fields.Product_Pallet_No;
            filter_field.Criteria = product_pallet;
            filter.Add(filter_field);

            filter_field = new WS_PO_Carton_Detail_Filter();
            filter_field.Field = WS_PO_Carton_Detail_Fields.Nav_pallet_No;
            filter_field.Criteria = nav_pallet;
            filter.Add(filter_field);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
