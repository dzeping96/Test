
using AsteriskSnorrefood.Service.WS_Item_Ledger_Entry_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class ItemLedgerEntryBiz : BaseService<WS_Item_Ledger_Entry_Service.WS_Item_Ledger_Entry_Service>
    {
        private WS_Item_Ledger_Entry_Service.WS_Item_Ledger_Entry_Service svc;
        private const string extension = "Page/WS_Item_Ledger_Entry";
        public ItemLedgerEntryBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        } 

        public List<WS_Item_Ledger_Entry> GetMultiple( string itemno)
        {
            List<WS_Item_Ledger_Entry_Filter> filters = new List<WS_Item_Ledger_Entry_Filter>();
            WS_Item_Ledger_Entry_Filter filter = new WS_Item_Ledger_Entry_Filter();
            filter.Field = WS_Item_Ledger_Entry_Fields.Item_No;
            filter.Criteria = itemno;
            filters.Add(filter);  
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        }
    }
}
