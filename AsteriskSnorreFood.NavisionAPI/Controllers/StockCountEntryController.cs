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

    public class StockCountEntryController : BaseController
    {
        public HttpResponseMessage PostStockCountEntry(List<WS_StockCount_Submit> rows)
        {
            var cl = new ContolLog();
            try
            {
                List<WS_StockCount_Submit> listSubmit = new List<WS_StockCount_Submit>();
                foreach (var row in rows)
                {
                    row.Stock_Count_NoSpecified = true;
                    row.Counted_QuantitySpecified = true;
                    if (string.IsNullOrEmpty(row.Item_No)) {
                        row.Record_with_No_Detail = true;
                    }
                    row.Record_with_No_DetailSpecified = true;
                    if (!string.IsNullOrEmpty(row.Nav_Carton_No))
                    {
                        row.Count_by_Carton = true;
                        row.Count_by_CartonSpecified = true;
                    }
                    if (row.Nav_Carton_No.Length <= 20) {
                        listSubmit.Add(row);
                    }
                }
                StockCountSubmitBiz Obj = new StockCountSubmitBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                Obj.InsertMultiple(ref listSubmit); 
                cl.Message = "Done";
                var response = Request.CreateResponse<ContolLog>(HttpStatusCode.Accepted, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<ContolLog>(HttpStatusCode.InternalServerError, cl);
                return response;
            }

        }

        public HttpResponseMessage PutStockCountEntry(WS_WH_Pick_List row)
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

        public HttpResponseMessage GetStockCountEntry(string id)
        {
            var cl = new ContolLog();
            try
            {

                StockTakeBiz STBz = new StockTakeBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var rowST = STBz.GetActiveControl("StockTake");
                if (rowST == null)
                {
                    throw new Exception("No active control found.");
                }

                CodeUnitStockCountBiz ObjCU = new CodeUnitStockCountBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                ObjCU.ValidateLaneNo(id);
                string doc_no = ObjCU.GetStockTakeDoc(CurrentUser.Username, DateTime.Now);
                StockCountEntryBiz ObjSC = new StockCountEntryBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WS_StockCount_Entry entry = ObjSC.Get(doc_no, 0);
                cl.Entry = entry; 
                if (cl.Entry != null)
                {
                    cl.Entry.Stock_Take_Period = rowST.Stock_Take_Period;
                }

                PalletStatusBiz ObjPS = new PalletStatusBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                cl.ListPalletStatus = ObjPS.GetPalletStatusByLaneNo(id);

                PalletDetailBiz ObjPD = new PalletDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                cl.ListPalletDetail = ObjPD.GetPalletDetailByLaneNo(id);

                var response = Request.CreateResponse<ContolLog>(HttpStatusCode.OK, cl);
                return response;
            }
            catch (Exception ex)
            {
                cl.Message = ex.Message;
                var response = Request.CreateResponse<ContolLog>(HttpStatusCode.InternalServerError, cl);
                return response;
            }
        }
    }

    public class ContolLog
    {
        public WS_StockCount_Entry Entry { get; set; }
        public List<WS_Pallet_Status> ListPalletStatus { get; set; }
        public List<WS_Pallet_Detail> ListPalletDetail { get; set; }
        public string Message { get; set; }
    }
}


