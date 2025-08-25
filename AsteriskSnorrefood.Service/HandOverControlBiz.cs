
using AsteriskSnorrefood.Service.WS_Hand_Over_Control_Service; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class HandOverControlBiz : BaseService<WS_Hand_Over_Control_Service.WS_Hand_Over_Control_Service>
    {
        private WS_Hand_Over_Control_Service.WS_Hand_Over_Control_Service svc;
        private const string extension = "Page/WS_Hand_Over_Control";

        public HandOverControlBiz(string company)
        {
            svc = GetService(extension, company);
        }

        public HandOverControlBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_Hand_Over_Control Get(string doc_no)
        {
            List<WS_Hand_Over_Control_Filter> filters = new List<WS_Hand_Over_Control_Filter>();
            WS_Hand_Over_Control_Filter filter = new WS_Hand_Over_Control_Filter();
            filter.Field = WS_Hand_Over_Control_Fields.Record_Type;
            filter.Criteria = Record_Type.Control.ToString();
            filters.Add(filter);
            filter = new WS_Hand_Over_Control_Filter();
            filter.Field = WS_Hand_Over_Control_Fields.Hand_Over_No;
            filter.Criteria = doc_no;
            filters.Add(filter);
            return svc.ReadMultiple(filters.ToArray(), null, 0).FirstOrDefault();
        } 
    }
}
