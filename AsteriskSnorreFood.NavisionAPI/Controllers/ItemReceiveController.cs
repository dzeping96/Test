using AsteriskSnorrefood.Service;
using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Linq;
using System.Collections.Generic;
using AsteriskSnorrefood.Service.WS_PO_Item_To_Receive_Service;
using AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service;
using System.Globalization;
using AsteriskSnorrefood.Service.WS_PO_Pallet_Master_Service;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;

namespace AsteriskSnorreFood.NavisionAPI.Controllers
{

    public class ItemReceiveController : BaseController
    {
        //public HttpResponseMessage PostWareHousePickList(WS_WH_Pick_List row)
        //{
        //    try
        //    {
        //        WareHousePickListBiz Obj = new WareHousePickListBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
        //        Obj.Insert(ref row);
        //        var response = Request.CreateResponse<WS_WH_Pick_List>(HttpStatusCode.Accepted, row);
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new HttpResponseException(HttpStatusCode.InternalServerError);
        //    }

        //}

        public HttpResponseMessage PutWareHousePickList(WS_PO_Carton_Detail row)
        {
            var row_return = new ReceiveCartonDetail();
            try
            {
                 
                WS_PO_Carton_Detail cd = new WS_PO_Carton_Detail()
                {
                    Bin_No = row.Bin_No,
                    Carton_No = row.Carton_No, //must be three digits
                    Document_Type = (AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service.Document_Type), row.Document_Type.ToString()),
                    Document_TypeSpecified = true,
                    Expiration_Date = row.Expiration_Date,
                    Expiration_DateSpecified = true,
                    Item_Description = row.Item_Description,
                    Item_No = row.Item_No,
                    Nav_pallet_No = row.Nav_pallet_No,
                    Product_Pallet_No = row.Product_Pallet_No,
                    Product_Pallet_NoSpecified = true,
                    PO_No = row.PO_No,
                    Weight = row.Weight,
                    WeightSpecified = true,
                    WH_Lane_No = row.Bin_No,
                    Weight_UOM = row.Weight_UOM,
                    Document_Line_No = row.Document_Line_No,
                    Document_Line_NoSpecified = true
                };

                ReceiveCartonDetailBiz ObjR = new ReceiveCartonDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_carons = ObjR.GetMultiple(cd.Document_Type.ToString(), cd.PO_No, cd.Item_No, cd.Product_Pallet_No.ToString(), cd.Nav_pallet_No);
                int last_cartonno = 1;
                foreach (var item in list_carons) {
                    if (last_cartonno < Convert.ToInt32(item.Carton_No)) {
                        last_cartonno = Convert.ToInt32(item.Carton_No);
                    }
                }
                cd.Carton_No = (last_cartonno + 1).ToString("D3"); 
                ObjR.Insert(ref cd);
                PalletMasterBiz ObjPM = new PalletMasterBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = ObjPM.GetMultiple(row.Document_Type.ToString(), row.PO_No);
                row_return.Pallets = list_items;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.OK, row_return);
                return response;
            }
            catch (Exception ex)
            {
                row_return.Message = ex.Message;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.InternalServerError, row_return);
                return response;
            }
        }

        public HttpResponseMessage GetItemReceive(string doctype, string docno)
        {
            var row_list = new ItemReceive();
            try
            {
                ItemReceiveBiz Obj = new ItemReceiveBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = Obj.GetMultiple(doctype, docno);
                row_list.Items = list_items;
                var response = Request.CreateResponse<ItemReceive>(HttpStatusCode.OK, row_list);
                return response;
            }
            catch (Exception ex)
            {
                row_list.Message = ex.Message;
                var response = Request.CreateResponse<ItemReceive>(HttpStatusCode.InternalServerError, row_list);
                return response;
            }
        }


        public HttpResponseMessage GetRemoveCarton(string pallet_no, string carton_no, string item_no)
        {
            var row_return = new ReceiveCartonDetail();
            try
            {
                ReceiveCartonDetailBiz ObjR = new ReceiveCartonDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var row = ObjR.Get(pallet_no, carton_no);
                ObjR.Delete(row);
                var list_items = ObjR.GetMultiple(row.Document_Type.ToString(), row.PO_No.ToString(), row.Item_No, row.Product_Pallet_No.ToString(), row.Nav_pallet_No.ToString());
                row_return.Items = list_items;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.OK, row_return);
                return response;
            }
            catch (Exception ex)
            {
                row_return.Message = ex.Message;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.InternalServerError, row_return);
                return response;
            }
        }

        public HttpResponseMessage GetAllPallet(string doctype, string pono)
        {
            var row_return = new ReceiveCartonDetail();
            try
            {
                PalletMasterBiz Obj = new PalletMasterBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = Obj.GetMultiple(doctype, pono);
                row_return.Pallets = list_items;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.OK, row_return);
                return response;
            }
            catch (Exception ex)
            {
                row_return.Message = ex.Message;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.InternalServerError, row_return);
                return response;
            }
        }

        public HttpResponseMessage PostItemReceive(WS_PO_Item_To_Receive row)
        {
            var row_return = new ReceiveCartonDetail();
            try
            {
                CodeUnitPO_IntegrationBiz Obj = new CodeUnitPO_IntegrationBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                int item_pallet = 0;
                string nav_pallet = string.Empty;
                Obj.GenPdtPallet(row.Document_No, row.Item_No, ref item_pallet, ref nav_pallet);
                if (row.IsStandard)
                {
                    List<WS_PO_Carton_Detail> lst = new List<WS_PO_Carton_Detail>();
                    for (int i = 0; i < row.NoOfCarton; i++)
                    {
                        WS_PO_Carton_Detail cd = new WS_PO_Carton_Detail()
                        {
                            Bin_No = row.BinNo,
                            Carton_No = (lst.Count() + 1).ToString("D3"),
                            Document_Type = (AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service.Document_Type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_PO_Carton_Detail_Service.Document_Type), row.Document_Type.ToString()),
                            Document_TypeSpecified = true,
                            Expiration_Date = DateTime.ParseExact(row.BestBefore, "dd/MM/yyyy", null, DateTimeStyles.AssumeLocal),
                            Expiration_DateSpecified = true,
                            Item_Description = row.Item_Description,
                            Item_No = row.Item_No,
                            Nav_pallet_No = nav_pallet,
                            Product_Pallet_No = item_pallet,
                            Product_Pallet_NoSpecified = true,
                            PO_No = row.Document_No,
                            Weight = row.CartonWeight,
                            WeightSpecified = true,
                            WH_Lane_No = row.BinNo,
                            Weight_UOM = row.Item_UOM,
                            Document_Line_No = row.Line_No,
                            Document_Line_NoSpecified = true
                        };
                        lst.Add(cd);
                    }
                    ReceiveCartonDetailBiz ObjR = new ReceiveCartonDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                    ObjR.InsertMultiple(ref lst);
                    //row_return.Items = lst;
                }
                PalletMasterBiz ObjPM = new PalletMasterBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = ObjPM.GetMultiple(row.Document_Type.ToString(), row.Document_No);
                row_return.Pallets = list_items;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.OK, row_return);
                return response;
            }
            catch (Exception ex)
            {
                row_return.Message = ex.Message;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.InternalServerError, row_return);
                return response;
            }
        }

       

        public HttpResponseMessage GetAllCartons(string doctype, string pono, string itemno, string product_pallet, string nav_pallet)
        {
            var row_return = new ReceiveCartonDetail();
            try
            {
                ReceiveCartonDetailBiz ObjR = new ReceiveCartonDetailBiz(GetCompanySetting(), CurrentUser.Username, CurrentUser.Password);
                var list_items = ObjR.GetMultiple(doctype, pono, itemno, product_pallet, nav_pallet);
                row_return.Items = list_items;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.OK, row_return);
                return response;
            }
            catch (Exception ex)
            {
                row_return.Message = ex.Message;
                var response = Request.CreateResponse<ReceiveCartonDetail>(HttpStatusCode.InternalServerError, row_return);
                return response;
            }
        }
    }

    public class ItemReceive
    {
        public List<WS_PO_Item_To_Receive> Items { get; set; }
        public string Message { get; set; }
    }

    public class ReceiveCartonDetail
    {
        public List<WS_PO_Carton_Detail> Items { get; set; }
        public List<WS_PO_Pallet_Master> Pallets { get; set; }
        public string Message { get; set; }
    }
}


