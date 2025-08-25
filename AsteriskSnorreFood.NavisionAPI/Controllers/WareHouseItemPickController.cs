using AsteriskSnorrefood.Service;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using AsteriskSnorrefood.Service.ProducWeightRequestService;
using AsteriskSnorrefood.Service.ProductWeightDetailService;
using AsteriskSnorrefood.Service.WS_ItemPickInsert_Service;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{
    [RoutePrefix("api/WareHouseItemPick")]
    public class WareHouseItemPickController : BaseController
    {

        [HttpPost]
        [Route("CheckExpiry")]
        public HttpResponseMessage CheckExpiry(WS_ItemPickInsert row)
        {
            int entryno = row.Pick_List_Entry_No;
            CartonExpire expire = new CartonExpire();
            try
            {
                WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                ItemPickInsertBiz ObjInsert = new ItemPickInsertBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WareHousePickListBiz ObjList = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WS_WH_Pick_List row_pl = ObjList.Get(row.Pick_List_Entry_No);
                string expiryMsg=ObjInsert.CheckExpiry(row_pl, row);
                expire.WaringMsg = expiryMsg;
                var response = Request.CreateResponse<CartonExpire>(HttpStatusCode.Accepted, expire);
                return response;
            }
            catch (Exception ex)
            {
                expire.Message = ex.Message;
                var response = Request.CreateResponse<CartonExpire>(HttpStatusCode.InternalServerError, expire);
                return response;
            }
        }

        public HttpResponseMessage PostWareHouseItemPick(WS_ItemPickInsert row)
        {
            int entryno = row.Pick_List_Entry_No;
            PickedList pickedlist = new PickedList();
            try
            { 
                WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                ItemPickInsertBiz ObjInsert = new ItemPickInsertBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WareHousePickListBiz ObjList = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                WS_WH_Pick_List row_pl = ObjList.Get(row.Pick_List_Entry_No);
                if (row.Deleted)
                {
                    WS_WH_ItemPick row_exist = Obj.Get(row.Pick_List_Entry_No, row.PL_Detail_Line_No);
                    if (row_exist != null)
                    {
                        Obj.Delete(row_exist);
                    }
                    row_pl.Qty_Picked = row_pl.Qty_Picked - row_exist.Qty_Picked;
                    row_pl.Qty_PickedSpecified = true; 
                    ObjList.Update(ref row_pl);
                }
                else
                {
                     ObjInsert.AddRow(row_pl, row);
                    //if (row.Full_Pallet_Pick)
                    //{

                    //    WS_WH_ItemPick row_exist = Obj.GetItemPickByPalletNo(row.Pick_List_Entry_No, row.Nav_pallet_No);
                    //    if (row_exist != null) throw new Exception("Pallet already exist."); 
                    //    row.Item_No = row_pl.Item_No;
                    //    row.Source_Doc_No = row_pl.Source_Doc_No;
                    //    row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                    //    row.Source_Doc_typeSpecified = true;
                    //    row.Pick_List_Entry_NoSpecified = true;
                    //    row.Source_Line_No = row_pl.Source_Line_No;
                    //    row.Source_Line_NoSpecified = true;
                    //    row.Shipment_Date = row_pl.Shipment_Date;
                    //    row.Shipment_DateSpecified = true;
                    //    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    //    row.Variant_Code = row_pl.Variant_Code;
                    //    row.Lot_No = row_pl.Lot_No;
                    //    row.Location_Code = row_pl.Location_Code;
                    //    ObjInsert.Insert(ref row);
                    //}
                    //else if (row.Partial_Carton)
                    //{

                    //    WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(row.Pick_List_Entry_No, row.Carton_No);
                    //    if (row_exist != null) throw new Exception("Carton already exist."); 
                    //    row.Item_No = row_pl.Item_No;
                    //    row.Source_Doc_No = row_pl.Source_Doc_No;
                    //    row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                    //    row.Source_Doc_typeSpecified = true;
                    //    row.Pick_List_Entry_NoSpecified = true;
                    //    row.Source_Line_No = row_pl.Source_Line_No;
                    //    row.Source_Line_NoSpecified = true;
                    //    row.Shipment_Date = row_pl.Shipment_Date;
                    //    row.Shipment_DateSpecified = true;
                    //    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    //    row.Variant_Code = row_pl.Variant_Code;
                    //    row.Lot_No = row_pl.Lot_No;
                    //    row.Location_Code = row_pl.Location_Code;
                    //    ObjInsert.Insert(ref row);  
                    //    //if (row_carton == null)
                    //    throw new Exception("Weight request has been submitted. Please refresh data in weighing machine pc.");
                    //}
                    //else
                    //{ 

                    //    WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(row.Pick_List_Entry_No, row.Carton_No);
                    //    if (row_exist != null) throw new Exception("Carton already exist.");
                    //    row.Item_No = row_pl.Item_No;
                    //    row.Source_Doc_No = row_pl.Source_Doc_No;
                    //    row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                    //    row.Source_Doc_typeSpecified = true;
                    //    row.Pick_List_Entry_NoSpecified = true;
                    //    row.Source_Line_No = row_pl.Source_Line_No;
                    //    row.Source_Line_NoSpecified = true;
                    //    row.Shipment_Date = row_pl.Shipment_Date;
                    //    row.Shipment_DateSpecified = true;
                    //    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    //    row.Variant_Code = row_pl.Variant_Code;
                    //    row.Lot_No = row_pl.Lot_No;
                    //    row.Location_Code = row_pl.Location_Code;
                    //    ObjInsert.Insert(ref row);
                    //}
                }
                var list = Obj.GetMultiple(entryno);
                foreach (var item in list) {
                    if (string.IsNullOrEmpty(item.Carton_No)) {
                        item.Carton_No = item.Nav_pallet_No;
                    }
                }
                pickedlist.Items = list;
                var response = Request.CreateResponse<PickedList>(HttpStatusCode.Accepted, pickedlist);
                return response;
            }
            catch (Exception ex)
            {
                pickedlist.Message = ex.Message;
                var response = Request.CreateResponse<PickedList>(HttpStatusCode.InternalServerError, pickedlist);
                return response;
            }
        }

        //public HttpResponseMessage PutWareHouseItemPick(WS_WH_ItemPick row)
        //{
        //    try
        //    {
        //        WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
        //        Obj.Insert(ref row);
        //        var response = Request.CreateResponse<WS_WH_ItemPick>(HttpStatusCode.Created, row);
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new HttpResponseException(HttpStatusCode.InternalServerError);
        //    }
        //}

        public HttpResponseMessage GetWareHouseItemPick(string id)
        {
            PickedList pickedlist = new PickedList();
            try
            {
                WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password); 
                var list_items = Obj.GetMultiple(Convert.ToInt32(id)); 
                pickedlist.Items = list_items;
                var response = Request.CreateResponse<PickedList>(HttpStatusCode.Accepted, pickedlist);
                return response;
            }
            catch (Exception ex)
            {
                pickedlist.Message = ex.Message;
                var response = Request.CreateResponse<PickedList>(HttpStatusCode.InternalServerError, pickedlist);
                return response;
            }
        }
    }

    public class PickedList
    {
        public List<WS_WH_ItemPick> Items { get; set; }
        public string Message { get; set; }
    }

    public class CartonExpire
    {
        public string WaringMsg { get; set; }
        public string Message { get; set; }
    }
}
