using AsteriskSnorrefood.Service;
using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Linq;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WS_Pallet_Detail_Service;
using AsteriskSnorrefood.Service.WS_Hand_Over_Control_Service;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

    public class HandOverController : BaseController
    {
        public HttpResponseMessage Get(string id)
        {
            var cl = new ProductionPackingModal();
            try
            {
                HandOverControlBiz Obj = new HandOverControlBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var row = Obj.Get(id);
                if (row == null) throw new Exception("Hand over control not found");
                ProductionPackingDetailBiz ObjPD = new ProductionPackingDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var rows = ObjPD.GetAllScanned(id);
                cl.Items = rows;
                var response = Request.CreateResponse<ProductionPackingModal>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<ProductionPackingModal>(HttpStatusCode.OK, cl);
                return response;
            }
        }
    }
 
}


