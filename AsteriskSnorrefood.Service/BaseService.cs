using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class BaseService<T> where T : new()
    {

        public string GetUrlSetting()
        {
            try
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["ServiceURL"] ?? "";
                return result;
            }
            catch (ConfigurationErrorsException ex)
            {
                throw ex;
            }
        }

        

        public string SvcUri
        {
            get
            {
                return GetUrlSetting();
            }
        }

        public string Username()
        {
            try
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_UserID"] ?? "";
                return result;
            }
            catch (ConfigurationErrorsException ex)
            {
                throw ex;
            }
        }

        public string Password()
        {
            try
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["NAV_Password"] ?? "";
                return result;
            }
            catch (ConfigurationErrorsException ex)
            {
                throw ex;
            }
        }


        public T GetService(string url_extension)
        {

            dynamic service = new T();
            service.Url = SvcUri + "/" + url_extension;
            ICredentials credentials = new NetworkCredential(Username(), Password());
            service.Credentials = credentials;
            return service;
        }

        public T GetService(string url_extension, string company)
        {
            dynamic service = new T();
            string url = SvcUri + "/" + Uri.EscapeDataString(company) + "/" + url_extension;
            service.Url = url;
            ICredentials credentials = new NetworkCredential(Username(), Password());
            service.Credentials = credentials;
            return service;
        }

        public T GetService(string url_extension, string username, string password)
        {

            dynamic service = new T();
            service.Url = SvcUri + "/" + url_extension;
            ICredentials credentials = new NetworkCredential(username, password);
            service.Credentials = credentials;
            return service;
        }

        public T GetService(string url_extension, string company, string username, string password)
        { 
            dynamic service = new T();
            string url = SvcUri + "/" + Uri.EscapeDataString(company) + "/" + url_extension;
            service.Url = url;
            ICredentials credentials = new NetworkCredential(username, password);
            service.Credentials = credentials;
            return service;
        }
    }
}
