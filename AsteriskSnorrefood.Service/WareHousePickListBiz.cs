
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class WareHousePickListBiz : BaseService<WS_WH_PickList_Service.WS_WH_Pick_List_Service>
    {
        private WS_WH_PickList_Service.WS_WH_Pick_List_Service svc;
        private const string extension = "Page/WS_WH_Pick_List";
        public WareHousePickListBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_WH_Pick_List Get(int entryno)
        {
           return svc.Read(Record_Type.Current.ToString(),entryno); 
        }

       
        public WS_WH_Pick_List GetRowByLaneLotLocation(string lane,string lot,string loc,string doctype,string docno,string lineno)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();

            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Wh_Lane_No;
            filter_field.Criteria = lane;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Lot_No;
            filter_field.Criteria = lot;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Location_Code;
            filter_field.Criteria = loc;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            filter_field.Criteria = doctype;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_No;
            filter_field.Criteria = docno;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Line_No;
            filter_field.Criteria = lineno.ToString();
            filter.Add(filter_field);

            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }

        public WS_WH_Pick_List Get(string doc_type,string docno,int lineno,int picklist_entryno)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();
            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            filter_field.Criteria = doc_type;
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_No;
            filter_field.Criteria = docno;
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Line_No;
            filter_field.Criteria = lineno.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Pick_List_Entry_No;
            filter_field.Criteria = picklist_entryno.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }

        public void Update(ref WS_WH_Pick_List row)
        { 
            svc.Update(ref row);
             
        }
        public void Add(ref WS_WH_Pick_List row)
        {
            svc.Create(ref row); 
        }
        public void Delete(WS_WH_Pick_List row)
        {
            svc.Delete(row.Key); 
        } 
        public void Insert(ref WS_WH_Pick_List row)
        { 
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_WH_Pick_List> row)
        {
            WS_WH_Pick_List[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_WH_Pick_List> row)
        {
            WS_WH_Pick_List[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }

        public List<WS_WH_Pick_List> GetWorkOrdersByDocNo(string docno)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();
            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            filter_field.Criteria = "WORM";
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_No;
            filter_field.Criteria = docno;
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Completed;
            filter_field.Criteria = false.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_WH_Pick_List> GetWorkOrders(string shipment_date)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();
            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            filter_field.Criteria = "WORM";
            filter.Add(filter_field);
            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Shipment_Date;
            filter_field.Criteria  =">=" + shipment_date;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.User_Created;
            filter_field.Criteria = false.ToString();
            filter.Add(filter_field); 

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Completed;
            filter_field.Criteria = false.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_WH_Pick_List> GetWorkOrdersByDocNoLineNo(string DocNo, string LineNo)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();
            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            filter_field.Criteria = "WORM";
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Doc_No;
            filter_field.Criteria = DocNo;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Source_Line_No;
            filter_field.Criteria = LineNo;
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.User_Created;
            filter_field.Criteria = false.ToString();
            filter.Add(filter_field);

            filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Completed;
            filter_field.Criteria = false.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_WH_Pick_List> GetMultiple(string doc_No)
        {
            List<WS_WH_Pick_List_Filter> filter = new List<WS_WH_Pick_List_Filter>();
            WS_WH_Pick_List_Filter filter_field = new WS_WH_Pick_List_Filter();
            filter_field.Field = WS_WH_Pick_List_Fields.Record_Type;
            filter_field.Criteria = Record_Type.Current.ToString();
            filter.Add(filter_field);
            WS_WH_Pick_List_Filter filter_field1 = new WS_WH_Pick_List_Filter();
            filter_field1.Field = WS_WH_Pick_List_Fields.Picked;
            filter_field1.Criteria = false.ToString();  
            filter.Add(filter_field1);
            filter_field1 = new WS_WH_Pick_List_Filter();
            filter_field1.Field = WS_WH_Pick_List_Fields.User_Created;
            filter_field1.Criteria = false.ToString();
            filter.Add(filter_field1);
            if (!string.IsNullOrEmpty(doc_No)) {
                WS_WH_Pick_List_Filter filter_field2 = new WS_WH_Pick_List_Filter();
                filter_field2.Field = WS_WH_Pick_List_Fields.Source_Doc_No;
                filter_field2.Criteria = doc_No.ToString();
                filter.Add(filter_field2);
            } 
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }
}
