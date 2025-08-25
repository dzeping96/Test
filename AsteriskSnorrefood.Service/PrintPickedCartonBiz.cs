
using AsteriskSnorrefood.Service.WS_Print_Picked_Carton_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class PrintPickedCartonBiz : BaseService<WS_Print_Picked_Carton_Service.WS_Print_Picked_Carton_Service>
    {
        private WS_Print_Picked_Carton_Service.WS_Print_Picked_Carton_Service svc;
        private const string extension = "Page/WS_Print_Picked_Carton";
        public PrintPickedCartonBiz(string company,string username,string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_Print_Picked_Carton Get(int entryno,int lineno)
        {
            return svc.Read(entryno, lineno);
        } 
        
    }
}
