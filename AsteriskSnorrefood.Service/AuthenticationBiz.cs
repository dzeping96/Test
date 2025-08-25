
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class AuthenticationBiz : BaseService<SystemService.SystemService>
    {
        private SystemService.SystemService svc;
        private const string extension = "SystemService";
        public AuthenticationBiz(string username,string password)
        {
            svc = GetService(extension, username, password);
        }

        public string[] GetAllCompanies()
        { 
            return svc.Companies();
        }
    }
}
