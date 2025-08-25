
using AsteriskSnorrefood.Service.WS_Location_Service;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class LocationBiz : BaseService<WS_Location_Service.WS_Location_Service>
    {
        private WS_Location_Service.WS_Location_Service svc;
        private const string extension = "Page/WS_Location";
        public LocationBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public LocationBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }
     
          
        public List<WS_Location> GetAll()
        {
            List<WS_Location_Filter> filters = new List<WS_Location_Filter>();
            WS_Location_Filter filter = new WS_Location_Filter();
            filter.Field = WS_Location_Fields.Name;
            filter.Criteria = "<>''";
            filters.Add(filter); 
            return svc.ReadMultiple(filters.ToArray(), null, 0).ToList();
        } 
    }
}
