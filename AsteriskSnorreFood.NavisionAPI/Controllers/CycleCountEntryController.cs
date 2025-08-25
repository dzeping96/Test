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

    public class CycleCountEntryController : BaseController
    {
        public HttpResponseMessage PostCycleCountEntry(List<WS_StockCount_Submit> rows)
        {
            var cl = new ContolLog();
            try
            {
                //foreach (var row in rows) {
                //    row.Stock_Count_NoSpecified = true;
                //    row.Counted_QuantitySpecified = true;
                //    row.Record_with_No_DetailSpecified = true;
                //    if (!string.IsNullOrEmpty(row.Nav_Carton_No)) {
                //        row.Count_by_Carton = true;
                //        row.Count_by_CartonSpecified = true; 
                //    }
                //} 
                //StockCountSubmitBiz Obj = new StockCountSubmitBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                //Obj.InsertMultiple(ref rows); 
                //if (rows.Count > 0) {
                //    //string doc_no = rows[0].Stock_Take_Doc_No;
                //    //StockCountEntryBiz ObjSC = new StockCountEntryBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                //    //WS_StockCount_Entry entry = ObjSC.Get(doc_no, 0);
                //    //entry.Stock_Take_Status = Stock_Take_Status.Completed;
                //    //ObjSC.Update(ref entry);
                //}
                //cl.Message = "Done";
                //var response = Request.CreateResponse<ContolLog>(HttpStatusCode.Accepted, cl);
                //return response;
                List<WS_StockCount_Submit> listSubmit = new List<WS_StockCount_Submit>();
                foreach (var row in rows)
                {
                    row.Stock_Count_NoSpecified = true;
                    row.Counted_QuantitySpecified = true;
                    if (string.IsNullOrEmpty(row.Item_No))
                    {
                        row.Record_with_No_Detail = true;
                    }
                    row.Record_with_No_DetailSpecified = true;
                    if (!string.IsNullOrEmpty(row.Nav_Carton_No))
                    {
                        row.Count_by_Carton = true;
                        row.Count_by_CartonSpecified = true;
                    }
                    if (row.Nav_Carton_No.Length <= 20)
                    {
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

        public HttpResponseMessage PutCycleCountEntry(WS_WH_Pick_List row)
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

        public HttpResponseMessage GetCycleCountEntry(string id)
        {
            var cl = new ContolLog();  
            try
            {
                StockTakeBiz STBz = new StockTakeBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var rowST = STBz.GetActiveControl("CycleCount");
                if (rowST == null)
                { 
                    throw new Exception("No active control found.");
                }
                CodeUnitStockCountBiz ObjCU = new CodeUnitStockCountBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                string doc_no = ObjCU.GetStockTakeDoc(CurrentUser.Username, DateTime.Now);
                StockCountEntryBiz ObjSC = new StockCountEntryBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WS_StockCount_Entry entry = ObjSC.Get(doc_no, 0);
                cl.Entry = entry;
                if (cl.Entry != null)
                {
                    cl.Entry.Stock_Take_Period = rowST.Stock_Take_Period;
                } 
                PalletStatusBiz ObjPS = new PalletStatusBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                cl.ListPalletStatus = ObjPS.GetPalletStatusByPeriod(rowST.Stock_Take_Period);
                PalletDetailBiz ObjPD=new PalletDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                cl.ListPalletDetail = ObjPD.GetPalletDetailByPeriod(rowST.Stock_Take_Period); 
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
     
}


