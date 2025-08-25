
using AsteriskSnorrefood.Service.WS_StockCount_Entry_Service;
using AsteriskSnorrefood.Service.WS_StockTake_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class StockCountEntryBiz : BaseService<WS_StockCount_Entry_Service.WS_StockCount_Entry_Service>
    {
        private WS_StockCount_Entry_Service.WS_StockCount_Entry_Service svc;
        private const string extension = "Page/WS_StockCount_Entry";
        public StockCountEntryBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_StockCount_Entry Get(string doc_no,int entryno)
        {
           return svc.Read(WS_StockCount_Entry_Service.Record_Type.Document.ToString(), doc_no, entryno); 
        }

        public void Update(ref WS_StockCount_Entry row)
        { 
            svc.Update(ref row);
             
        }
        public void Delete(WS_StockCount_Entry row)
        {
            svc.Delete(row.Key); 
        } 
        public void Insert(ref WS_StockCount_Entry row)
        { 
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_StockCount_Entry> row)
        {
            WS_StockCount_Entry[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_StockCount_Entry> row)
        {
            WS_StockCount_Entry[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }

        public List<WS_StockCount_Entry> GetMultiple(string doc_No)
        {
            List<WS_StockCount_Entry_Filter> filter = new List<WS_StockCount_Entry_Filter>();
            //WS_StockCount_Entry_Filter filter_field = new WS_StockCount_Entry_Filter();
            //filter_field.Field = WS_StockCount_Entry_Fields.Record_Type;
            //filter_field.Criteria = Record_Type.Current.ToString();
            //filter.Add(filter_field);   
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public WS_StockCount_Entry GetActive()
        {
            List<WS_StockCount_Entry_Filter> filter = new List<WS_StockCount_Entry_Filter>();
            WS_StockCount_Entry_Filter filter_field = new WS_StockCount_Entry_Filter();
            filter_field.Field = WS_StockCount_Entry_Fields.Record_Type;
            filter_field.Criteria = WS_StockTake_Service.Record_Type.Control.ToString();
            filter.Add(filter_field);
            filter_field = new WS_StockCount_Entry_Filter();
            filter_field.Field = WS_StockCount_Entry_Fields.Stock_Take_Status;
            filter_field.Criteria = WS_StockTake_Service.Stock_Take_Status.Active.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }
    }

    public class StockTakeBiz : BaseService<WS_StockTake_Service.WS_StockTake_Service>
    {
        private WS_StockTake_Service.WS_StockTake_Service svc;
        private const string extension = "Page/WS_StockTake";
        public StockTakeBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
  
        public WS_StockTake GetActiveControl(string type)
        {
            List<WS_StockTake_Filter> filter = new List<WS_StockTake_Filter>();

            WS_StockTake_Filter filter_field = new WS_StockTake_Filter();
            filter_field.Field = WS_StockTake_Fields.Record_Type;
            filter_field.Criteria = WS_StockTake_Service.Record_Type.Control.ToString();
            filter.Add(filter_field);

            filter_field = new WS_StockTake_Filter();
            filter_field.Field = WS_StockTake_Fields.Stock_Take_Type;
            filter_field.Criteria = type;
            filter.Add(filter_field);

            filter_field = new WS_StockTake_Filter();
            filter_field.Field = WS_StockTake_Fields.Stock_Take_Status;
            filter_field.Criteria = WS_StockTake_Service.Stock_Take_Status.Active.ToString(); 
            filter.Add(filter_field); 

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList().FirstOrDefault(); ;
        }
    }
}
