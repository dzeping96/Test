
using AsteriskSnorrefood.Service.WS_StockCount_Submit_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class StockCountSubmitBiz : BaseService<WS_StockCount_Submit_Service.WS_StockCount_Submit_Service>
    {
        private WS_StockCount_Submit_Service.WS_StockCount_Submit_Service svc;
        private const string extension = "Page/WS_StockCount_Submit";
        public StockCountSubmitBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
            
        } 
        
        public void Update(ref WS_StockCount_Submit row)
        { 
            svc.Update(ref row);
             
        }
        public void Delete(WS_StockCount_Submit row)
        {
            svc.Delete(row.Key); 
        } 
        public void Insert(ref WS_StockCount_Submit row)
        { 
            svc.Create(ref row);  
        }

        public void InsertMultiple(ref List<WS_StockCount_Submit> row)
        {
            WS_StockCount_Submit[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_StockCount_Submit> row)
        {
            WS_StockCount_Submit[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList(); 
        }

         
    }
}
