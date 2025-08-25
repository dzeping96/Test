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

    public class PalletDetailController : BaseController
    {
        public HttpResponseMessage GetPalletDetail(string id)
        {
            var cl = new CartonList();
            try
            {
                PalletDetailBiz ObjPD = new PalletDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var rows = ObjPD.GetPalletDetailByPalletNo(id);
                cl.Items = rows;
                var response = Request.CreateResponse<CartonList>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<CartonList>(HttpStatusCode.OK, cl);
                return response;
            }
        }
    }

    public class CartonList
    {
        public List<WS_Pallet_Detail> Items { get; set; }
        public string Message { get; set; }
    }

}


