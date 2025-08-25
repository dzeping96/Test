
using AsteriskSnorreFood.NavisionAPI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

   [Authorize(Roles = "user")]
    public class BaseController : ApiController
    {

        public NavisionUser CurrentUser 
        {
            get {
                ClaimsIdentity claimsIdentity = User.Identity as ClaimsIdentity;
                var claims = claimsIdentity.Claims.Select(x => new { type = x.Type, value = x.Value });
                var user = claims.SingleOrDefault(r => r.type == "username");
                var pwd = claims.SingleOrDefault(r => r.type == "password");
                return new NavisionUser() { Username = user.value, Password = pwd.value };
            } 
        } 

        public string GetCompanySetting()
        {
            try
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["Company"] ?? "";
                return result;
            }
            catch (ConfigurationErrorsException ex)
            {
                throw ex;
            }
        }
        
        protected   IEnumerable<string> SplitByLength(string str, int maxLength)
        {
            for (int index = 0; index < str.Length; index += maxLength)
            {
                yield return str.Substring(index, Math.Min(maxLength, str.Length - index));
            }
        }

        protected void InsertP5_Log(string module,string key_value,string errr_msg) {
            //P5_ErrorLog row = new P5_ErrorLog();
            //row.Log_TimeStamp = DateTime.Now;
            //row.Log_TimeStampSpecified = true;
            //row.Module = module;
            //row.Key_Value = key_value;
            //var split_error = SplitByLength(errr_msg, 250);
            //int index = 1;
            //foreach (var desc in split_error) {
            //    if(index ==1)  row.Description_1 = desc; 
            //    if (index == 2) row.Description_2 = desc;
            //    if (index == 3) {
            //        row.Description_3 = desc;
            //        break;
            //    } 
            //    index++;
            //}
            //P5ErrorLogData Obj = new P5ErrorLogData(GetP5CompanySetting());
            //Obj.Add(ref row);
        }

    }
}
