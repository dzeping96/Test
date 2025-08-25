using AsteriskSnorrefood.Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Linq;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WS_StockCount_Entry_Service;
using AsteriskSnorrefood.Service.WS_Pallet_Status_Service;
using AsteriskSnorrefood.Service.WS_Pallet_Detail_Service;
using AsteriskSnorrefood.Service.WS_StockCount_Submit_Service;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

    public class PalletStatusController : BaseController
    { 
        public HttpResponseMessage GetPalletStatus(string id)
        {
            var ps = new List<WS_Pallet_Status>(); 
            try
            {
                int skip_rows = Convert.ToInt32(id);
                PalletStatusBiz ObjPS = new PalletStatusBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                //ps = ObjPS.GetMultiple(id);
                var queryResult  = ps.Skip(skip_rows).Take(1000).ToList();
                var response = Request.CreateResponse<List<WS_Pallet_Status>>(HttpStatusCode.OK, queryResult);
                return response;
            }
            catch (Exception ex)
            { 
                var response = Request.CreateResponse<String>(HttpStatusCode.InternalServerError, ex.Message);
                return response; 
            }
        }
    }


  

}


