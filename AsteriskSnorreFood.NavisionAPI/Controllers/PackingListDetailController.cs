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
using AsteriskSnorrefood.Service.WS_Packing_List_Detail_Service;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

    [RoutePrefix("api/PackingListDetail")]
    public class PackingListDetailController : BaseController
    {
        [HttpGet]
        [Route("GetPackListDetailByPlNoPalletNo/{pl_no}/{pallet_no}")]
        public HttpResponseMessage GetPackListDetailByPlNoPalletNo(string pl_no, string pallet_no)
        {
            var cl = new PackingListDetailList();
            try
            {
                PackingListDetailBiz ObjPD = new PackingListDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var rows = ObjPD.GetPackingListByPLEntryNoPalletNo(pl_no, pallet_no);
                cl.Items = rows;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
        }


        [HttpGet]
        [Route("CreatePalletNo/{pl_no}/{pallet_no}")]
        public HttpResponseMessage CreatePalletNo(string pl_no,int pallet_no)
        {
            var cl = new PackingListDetailList();
            try
            {
                CodeUnit_Aio_Management_Biz ObjCU=new CodeUnit_Aio_Management_Biz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                ObjCU.CreatePackingPallet(pl_no, pallet_no);
                PackingListDetailBiz ObjPD = new PackingListDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);  
                var rows = ObjPD.GetPackingListByPLEntryNoPalletNo(pl_no, pallet_no.ToString());
                cl.Items = rows;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
        }


        [HttpPost] 
        public HttpResponseMessage Post(WS_Packing_List_Detail row)
        {
            var cl = new PackingListDetailList();
            try
            {
                PackingListDetailBiz ObjPD = new PackingListDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                if (row.IsDeleted)
                {
                    var rowDelete = ObjPD.Get("Current", row.Packing_List_No, "Carton", row.Line_No);
                    if (rowDelete != null)
                    {
                        ObjPD.Delete(rowDelete);
                    }
                }else
                {
                    CodeUnit_Aio_Management_Biz ObjCU = new CodeUnit_Aio_Management_Biz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                    ObjCU.VerifyCarton(row.Packing_List_No, row.Packing_Pallet_No, row.Nav_Carton_No,row.PickByPallet);
                } 
                var rows = ObjPD.GetPackingListByPLEntryNoPalletNo(row.Packing_List_No, row.Packing_Pallet_No.ToString());
                cl.Items = rows;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<PackingListDetailList>(HttpStatusCode.OK, cl);
                return response;
            }
        }

    }

    public class PackingListDetailList
    {
        public List<WS_Packing_List_Detail> Items { get; set; }
        public string Message { get; set; }
    }

}


