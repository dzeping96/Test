
using AsteriskSnorrefood.Service.WS_Packing_List_Detail_Service; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PackingListDetailBiz : BaseService<WS_Packing_List_Detail_Service.WS_Packing_List_Detail_Service>
    {
        private WS_Packing_List_Detail_Service.WS_Packing_List_Detail_Service svc;
        private const string extension = "Page/WS_Packing_List_Detail";
        public PackingListDetailBiz(string company)
        {
            svc = GetService(extension, company);
        }

        public PackingListDetailBiz(string company,string username,string password)
        {
            svc = GetService(extension, company,username, password);
        }

        public WS_Packing_List_Detail Get(string record_type,string pl_no,string trn_type, int line_no)
        { 
            return svc.Read(record_type, pl_no, trn_type, line_no);
        }

        public void Update(ref WS_Packing_List_Detail row)
        { 
            svc.Update(ref row);
             
        }
        public void Delete(WS_Packing_List_Detail row)
        {
            svc.Delete(row.Key); 
        }
         
        public void Insert(ref WS_Packing_List_Detail row)
        { 
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_Packing_List_Detail> row)
        {
            WS_Packing_List_Detail[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_Packing_List_Detail> row)
        {
            WS_Packing_List_Detail[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }

        public List<WS_Packing_List_Detail> GetPackingListByPLEntryNoPalletNo(string pl_no,  string pallet_no)
        {
            List<WS_Packing_List_Detail_Filter> filter = new List<WS_Packing_List_Detail_Filter>();
            WS_Packing_List_Detail_Filter filter_field = new WS_Packing_List_Detail_Filter();
            filter_field.Field = WS_Packing_List_Detail_Fields.Packing_List_No;
            filter_field.Criteria = pl_no;
            filter.Add(filter_field);
             
            filter_field = new WS_Packing_List_Detail_Filter();
            filter_field.Field = WS_Packing_List_Detail_Fields.Packing_Pallet_No;
            filter_field.Criteria = pallet_no;
            filter.Add(filter_field);
             
            filter_field = new WS_Packing_List_Detail_Filter();
            filter_field.Field = WS_Packing_List_Detail_Fields.Transaction_Type;
            filter_field.Criteria = Transaction_Type.Carton.ToString();
            filter.Add(filter_field);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
