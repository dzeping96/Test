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
using AsteriskSnorrefood.Service.WS_Production_Packing_Detail_Service;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{
    [RoutePrefix("api/ProductionPacking")]
    public class ProductionPackingController : BaseController
    {
        [HttpGet]
        [Route("GetProductionPacking/{doc_no}/{carton_no}")]
        public HttpResponseMessage GetProductionPacking(string doc_no,string carton_no)
        {
            var cl = new ProductionPackingModal();
            try
            {
                ProductionPackingDetailBiz Obj = new ProductionPackingDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var row = Obj.Get(doc_no, carton_no);
                if (row != null)
                {
                    row.Scan_Received_Status = Scan_Received_Status.Scanned;
                    row.Scan_Received_StatusSpecified = true;
                    row.Scan_Received_By = CurrentUser.Username;
                    row.Scan_Received_Date = DateTime.Now.Date;
                    row.Scan_Received_DateSpecified = true;
                    row.Scan_Received_Time = new DateTime(1754, 1, 1);
                    row.Scan_Received_Time = row.Scan_Received_Time.Add(DateTime.Now.TimeOfDay);
                    row.Scan_Received_TimeSpecified = true;
                    Obj.Update(ref row);
                }
                var rows = Obj.GetAllScanned(doc_no);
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

    public class ProductionPackingModal
    {
        public List<WS_Production_Packing_Detail> Items { get; set; }
        public string Message { get; set; }
    }

}


