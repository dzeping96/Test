using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Linq;
using System.Collections.Generic; 

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

    public class CompanyController : BaseController
    {
        
        public HttpResponseMessage GetCompany(string id)
        {
            var picklist = new PickList();
            picklist.Message = GetCompanySetting();
            var response = Request.CreateResponse<PickList>(HttpStatusCode.OK, picklist);
            return response;
        }
    }
     
}


