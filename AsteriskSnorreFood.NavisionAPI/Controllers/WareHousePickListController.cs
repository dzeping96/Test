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

    public class WareHousePickListController : BaseController
    {
        public HttpResponseMessage PostWareHousePickList(WS_WH_Pick_List row)
        {
            try
            {
                WareHousePickListBiz Obj = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                Obj.Insert(ref row);
                var response = Request.CreateResponse<WS_WH_Pick_List>(HttpStatusCode.Accepted, row);
                return response;
            }
            catch (Exception ex)
            {
                throw new HttpResponseException(HttpStatusCode.InternalServerError);
            }

        }

        public HttpResponseMessage PutWareHousePickList(WS_WH_Pick_List row)
        {
            try
            {
                WareHousePickListBiz Obj = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                Obj.Insert(ref row);
                var response = Request.CreateResponse<WS_WH_Pick_List>(HttpStatusCode.Created, row);
                return response;
            }
            catch (Exception ex)
            {
                throw new HttpResponseException(HttpStatusCode.InternalServerError);
            }
        }

        public HttpResponseMessage GetWareHousePickList(string id)
        {
            var picklist = new PickList();
            try
            {
                WareHousePickListBiz Obj = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = Obj.GetMultiple(id);
               
                picklist.Items = list_items;
                var response = Request.CreateResponse<PickList>(HttpStatusCode.OK, picklist);
                return response;
            }
            catch (Exception ex)
            {
                picklist.Message = ex.Message;
                var response = Request.CreateResponse<PickList>(HttpStatusCode.InternalServerError, picklist);
                return response; 
            }
        }
    }

  

    public class PickList
    {
        public List<WS_WH_Pick_List> Items { get; set; }
        public string Message { get; set; }
    }
}


