
using AsteriskSnorrefood.Service.WS_ItemPickInsert_Service;
using AsteriskSnorrefood.Service.WS_Pallet_Detail_Service;
using AsteriskSnorrefood.Service.WS_Pallet_Status_Service;
using AsteriskSnorrefood.Service.WS_WH_ItemPick_Service;
using AsteriskSnorrefood.Service.WS_WH_PickList_Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class WareHouseItemPickBiz : BaseService<WS_WH_ItemPick_Service.WS_WH_ItemPick_Service>
    {
        private WS_WH_ItemPick_Service.WS_WH_ItemPick_Service svc;
        private const string extension = "Page/WS_WH_ItemPick";
        public WareHouseItemPickBiz(string company)
        {
            svc = GetService(extension, company);
        }
        public WareHouseItemPickBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public WS_WH_ItemPick Get(int entry_no, int detail_no)
        {
            return svc.Read(entry_no, detail_no);
        }

        public void Update(ref WS_WH_ItemPick row)
        {
            svc.Update(ref row);
        }
        public void Delete(WS_WH_ItemPick row)
        {
            svc.Delete(row.Key);
        }

        public void Insert(ref WS_WH_ItemPick row)
        {
            svc.Create(ref row);
        }

        public void InsertMultiple(ref List<WS_WH_ItemPick> row)
        {
            WS_WH_ItemPick[] temp = row.ToArray();
            svc.CreateMultiple(ref temp);
            row = temp.ToList();
        }

        public void UpdateMultiple(ref List<WS_WH_ItemPick> row)
        {
            WS_WH_ItemPick[] temp = row.ToArray();
            svc.UpdateMultiple(ref temp);
            row = temp.ToList();
        }

        public WS_WH_ItemPick GetItemPickByPalletNo(int entryno, string pallet_no)
        {
            List<WS_WH_ItemPick_Filter> filter = new List<WS_WH_ItemPick_Filter>();
            WS_WH_ItemPick_Filter filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Reference_PL_Entry_No;
            filter_field.Criteria = entryno.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Nav_pallet_No;
            filter_field.Criteria = pallet_no;
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Full_Pallet_Pick;
            filter_field.Criteria = true.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }

        public WS_WH_ItemPick GetItemPickByCartonNoDocNo(string docno, string carton_no, string line_no)
        {
            List<WS_WH_ItemPick_Filter> filter = new List<WS_WH_ItemPick_Filter>();
            WS_WH_ItemPick_Filter filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Source_Doc_No;
            filter_field.Criteria = docno.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Carton_No;
            filter_field.Criteria = carton_no;
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Partial_Carton;
            filter_field.Criteria = true.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Source_Line_No;
            filter_field.Criteria = line_no;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }


        public WS_WH_ItemPick GetItemPickByCartonNo(int entryno, string carton_no)
        {
            List<WS_WH_ItemPick_Filter> filter = new List<WS_WH_ItemPick_Filter>();
            WS_WH_ItemPick_Filter filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Reference_PL_Entry_No;
            filter_field.Criteria = entryno.ToString();
            filter.Add(filter_field);
            filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Carton_No;
            filter_field.Criteria = carton_no;
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).FirstOrDefault();
        }

        public List<WS_WH_ItemPick> GetMultiple(int entryno)
        {
            List<WS_WH_ItemPick_Filter> filter = new List<WS_WH_ItemPick_Filter>();
            WS_WH_ItemPick_Filter filter_field = new WS_WH_ItemPick_Filter();
            //filter_field.Field = WS_WH_ItemPick_Fields.Record_Type;
            //filter_field.Criteria = Record_Type.Current.ToString();
            //filter.Add(filter_field);
            //WS_WH_Pick_List_Filter filter_field1 = new WS_WH_Pick_List_Filter();
            //filter_field1.Field = WS_WH_Pick_List_Fields.Source_Doc_type;
            //filter_field1.Criteria = doc_Type;
            //filter.Add(filter_field1); 
            WS_WH_ItemPick_Filter filter_field2 = new WS_WH_ItemPick_Filter();
            filter_field2.Field = WS_WH_ItemPick_Fields.Reference_PL_Entry_No;
            filter_field2.Criteria = entryno.ToString();
            filter.Add(filter_field2);

            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }

        public List<WS_WH_ItemPick> GetMultipleByEntryNo(int entryno)
        {
            List<WS_WH_ItemPick_Filter> filter = new List<WS_WH_ItemPick_Filter>();
            WS_WH_ItemPick_Filter filter_field = new WS_WH_ItemPick_Filter();
            filter_field.Field = WS_WH_ItemPick_Fields.Pick_List_Entry_No;
            filter_field.Criteria = entryno.ToString();
            filter.Add(filter_field);
            return svc.ReadMultiple(filter.ToArray(), null, 0).ToList();
        }
    }

    public class ItemPickInsertBiz : BaseService<WS_ItemPickInsert_Service.WS_ItemPickInsert_Service>
    {
        private WS_ItemPickInsert_Service.WS_ItemPickInsert_Service svc;
        private const string extension = "Page/WS_ItemPickInsert";
        private string _Company { get; set; }
        private string _Username { get; set; }
        private string _Password { get; set; }
        public ItemPickInsertBiz(string company, string username, string password)
        {
            _Company = company;
            _Username = username;
            _Password = password;
            svc = GetService(extension, company, username, password);
        }
        public void Update(ref WS_ItemPickInsert row)
        {
            svc.Update(ref row);
        }
        public void Delete(WS_WH_ItemPick row)
        {
            svc.Delete(row.Key);
        }
        public void Insert(ref WS_ItemPickInsert row)
        {
            svc.Create(ref row);
        }

        //public void AddRow(WS_WH_Pick_List row_pl, WS_ItemPickInsert row) {
        //    WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(_Company, _Username, _Password);  
        //    if (row.Full_Pallet_Pick)
        //    { 
        //        WS_WH_ItemPick row_exist = Obj.GetItemPickByPalletNo(row.Pick_List_Entry_No, row.Nav_pallet_No);
        //        if (row_exist != null) throw new Exception("Pallet already exist.");
        //        row.Item_No = row_pl.Item_No;
        //        row.Source_Doc_No = row_pl.Source_Doc_No;
        //        row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
        //        row.Source_Doc_typeSpecified = true;
        //        row.Pick_List_Entry_NoSpecified = true;
        //        row.Source_Line_No = row_pl.Source_Line_No;
        //        row.Source_Line_NoSpecified = true;
        //        row.Shipment_Date = row_pl.Shipment_Date;
        //        row.Shipment_DateSpecified = true;
        //        row.WH_Lane_No = row_pl.Wh_Lane_No;
        //        row.Variant_Code = row_pl.Variant_Code;
        //        row.Lot_No = row_pl.Lot_No;
        //        row.Location_Code = row_pl.Location_Code;
        //        Insert(ref row);
        //    }
        //    else if (row.Partial_Carton)
        //    {

        //        WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(row.Pick_List_Entry_No, row.Carton_No);
        //        if (row_exist != null) throw new Exception("Carton already exist.");
        //        row.Item_No = row_pl.Item_No;
        //        row.Source_Doc_No = row_pl.Source_Doc_No;
        //        row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
        //        row.Source_Doc_typeSpecified = true;
        //        row.Pick_List_Entry_NoSpecified = true;
        //        row.Source_Line_No = row_pl.Source_Line_No;
        //        row.Source_Line_NoSpecified = true;
        //        row.Shipment_Date = row_pl.Shipment_Date;
        //        row.Shipment_DateSpecified = true;
        //        row.WH_Lane_No = row_pl.Wh_Lane_No;
        //        row.Variant_Code = row_pl.Variant_Code;
        //        row.Lot_No = row_pl.Lot_No;
        //        row.Location_Code = row_pl.Location_Code;
        //        Insert(ref row);
        //        //if (row_carton == null)
        //        throw new Exception("Weight request has been submitted. Please refresh data in weighing machine pc.");
        //    }
        //    else
        //    {

        //        WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(row.Pick_List_Entry_No, row.Carton_No);
        //        if (row_exist != null) throw new Exception("Carton already exist.");
        //        row.Item_No = row_pl.Item_No;
        //        row.Source_Doc_No = row_pl.Source_Doc_No;
        //        row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
        //        row.Source_Doc_typeSpecified = true;
        //        row.Pick_List_Entry_NoSpecified = true;
        //        row.Source_Line_No = row_pl.Source_Line_No;
        //        row.Source_Line_NoSpecified = true;
        //        row.Shipment_Date = row_pl.Shipment_Date;
        //        row.Shipment_DateSpecified = true;
        //        row.WH_Lane_No = row_pl.Wh_Lane_No;
        //        row.Variant_Code = row_pl.Variant_Code;
        //        row.Lot_No = row_pl.Lot_No;
        //        row.Location_Code = row_pl.Location_Code;
        //        Insert(ref row);
        //    }
        //}

        private int CreateNewPickListRow(WS_WH_Pick_List row_master, WS_ItemPickInsert row)
        {
            WareHousePickListBiz Obj = new WareHousePickListBiz(_Company, _Username, _Password);
            var rowExist = Obj.GetRowByLaneLotLocation(row.WH_Lane_No, row.Lot_No, row.Location_Code, row_master.DocumentType, row_master.Source_Doc_No, row_master.Source_Line_No.ToString());
            if (rowExist != null) return rowExist.Pick_List_Entry_No;
            WS_WH_Pick_List rownew = row_master;
            rownew.Key = null;
            rownew.Pick_List_Entry_No = 0;
            rownew.Pick_List_Entry_NoSpecified = true;
            rownew.Lot_No = row.Lot_No;
            rownew.Wh_Lane_No = row.WH_Lane_No;
            rownew.User_Created = true;
            rownew.User_CreatedSpecified = true;
            Obj.Add(ref rownew);
            return rownew.Pick_List_Entry_No;
        }


        public string CheckExpiry(WS_WH_Pick_List row_pl, WS_ItemPickInsert row)
        {
            string expiryMessage = "";
            int master_entry = row_pl.Pick_List_Entry_No;
            WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(_Company, _Username, _Password);
            if (row.Full_Pallet_Pick)
            {
                PalletStatusBiz ObjPallet = new PalletStatusBiz(_Company, _Username, _Password);
                WS_Pallet_Status rowPS = ObjPallet.GetPallet(row.Nav_pallet_No);
                if (rowPS != null)
                {
                    if (rowPS.Expiration_Date <= DateTime.Now)
                    {
                        throw new Exception("Expired Item.");
                    }
                    else if (rowPS.Expiration_Date <= DateTime.Now.AddDays(30))
                    {
                        expiryMessage = "Expired within 1 month. Proceed to pick?";
                    }
                }
            }
            else if (row.Partial_Carton)
            {
                PalletDetailBiz ObjPD = new PalletDetailBiz(_Company, _Username, _Password);
                WS_Pallet_Detail rowPD = ObjPD.GetPallet(row.Carton_No);
                if (rowPD != null)
                {
                    if (rowPD.Expiraton_Date <= DateTime.Now)
                    {
                        throw new Exception("Expired Item.");
                    }
                    else if (rowPD.Expiraton_Date <= DateTime.Now.AddDays(30))
                    {
                        expiryMessage = "Expired within 1 month. Proceed to pick?";
                    }
                }
            }
            else
            {
                PalletDetailBiz ObjPD = new PalletDetailBiz(_Company, _Username, _Password);
                WS_Pallet_Detail rowPD = ObjPD.GetPallet(row.Carton_No);
                if (rowPD != null)
                {
                    if (rowPD.Expiraton_Date <= DateTime.Now)
                    {
                        throw new Exception("Expired Item.");
                    }
                    else if (rowPD.Expiraton_Date <= DateTime.Now.AddDays(30))
                    {
                        expiryMessage = "Expired within 1 month. Proceed to pick?";
                    }
                }
            }
            return expiryMessage;
        }


        public void AddRow(WS_WH_Pick_List row_pl, WS_ItemPickInsert row)
        {
            int master_entry = row_pl.Pick_List_Entry_No;
            WareHouseItemPickBiz Obj = new WareHouseItemPickBiz(_Company, _Username, _Password);
            if (row.Full_Pallet_Pick)
            {
                WS_WH_ItemPick row_exist = Obj.GetItemPickByPalletNo(master_entry, row.Nav_pallet_No);
                if (row_exist != null) throw new Exception("Pallet already exist.");
                PalletStatusBiz ObjPallet = new PalletStatusBiz(_Company, _Username, _Password);
                WS_Pallet_Status rowPS = ObjPallet.GetPallet(row.Nav_pallet_No);
                if (rowPS != null)
                {
                    if (rowPS.Wh_Lane_No == null) throw new Exception("Lane no. is required.");
                    row.WH_Lane_No = rowPS.Wh_Lane_No;
                    row.Lot_No = rowPS.Lot_No;
                    row.Location_Code = rowPS.Location_Code; 
                }
                else
                {
                    if (row_pl.Wh_Lane_No == null) throw new Exception("Lane no. is required.");
                    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    row.Lot_No = row_pl.Lot_No;
                    row.Location_Code = row_pl.Location_Code;
                }
                if (!row.WH_Lane_No.Equals(row_pl.Wh_Lane_No) || !row.Lot_No.Equals(row_pl.Lot_No))
                {
                    int entryno = CreateNewPickListRow(row_pl, row);
                    row.Pick_List_Entry_No = entryno;
                }
                row.Item_No = row_pl.Item_No;
                row.Source_Doc_No = row_pl.Source_Doc_No;
                row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                row.Source_Doc_typeSpecified = true;
                row.Pick_List_Entry_NoSpecified = true;
                row.Source_Line_No = row_pl.Source_Line_No;
                row.Source_Line_NoSpecified = true;
                row.Shipment_Date = row_pl.Shipment_Date;
                row.Shipment_DateSpecified = true;
                row.Variant_Code = row_pl.Variant_Code;
                row.Reference_PL_Entry_No = master_entry;
                row.Reference_PL_Entry_NoSpecified = true;
                Insert(ref row);
            }
            else if (row.Partial_Carton)
            {

                WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(master_entry, row.Carton_No);
                if (row_exist != null) throw new Exception("Carton already exist.");
                PalletDetailBiz ObjPD = new PalletDetailBiz(_Company, _Username, _Password);
                WS_Pallet_Detail rowPD = ObjPD.GetPallet(row.Carton_No);

                if (rowPD != null)
                {
                    if (rowPD.Wh_Lane_No == null) throw new Exception("Lane no. is required.");
                 
                    PalletStatusBiz ObjPallet = new PalletStatusBiz(_Company, _Username, _Password);
                    WS_Pallet_Status rowPS = ObjPallet.GetPallet(rowPD.Nav_Pallet_No);

                    if (rowPS != null)
                    {
                        row.WH_Lane_No = rowPS.Wh_Lane_No;
                        row.Lot_No = rowPS.Lot_No;
                        row.Location_Code = rowPS.Location_Code;
                    }
                    else
                    {
                        row.WH_Lane_No = rowPD.Wh_Lane_No;
                        row.Lot_No = rowPD.Lot_No;
                        row.Location_Code = row_pl.Location_Code;
                    }
                }
                else
                {
                    if (row_pl.Wh_Lane_No == null) throw new Exception("Lane no. is required.");
                    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    row.Lot_No = row_pl.Lot_No;
                    row.Location_Code = row_pl.Location_Code;
                }

                if (!row.WH_Lane_No.Equals(row_pl.Wh_Lane_No) || !row.Lot_No.Equals(row_pl.Lot_No))
                {
                    int entryno = CreateNewPickListRow(row_pl, row);
                    row.Pick_List_Entry_No = entryno;
                }

                row.Item_No = row_pl.Item_No;
                row.Source_Doc_No = row_pl.Source_Doc_No;
                row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                row.Source_Doc_typeSpecified = true;
                row.Pick_List_Entry_NoSpecified = true;
                row.Source_Line_No = row_pl.Source_Line_No;
                row.Source_Line_NoSpecified = true;
                row.Shipment_Date = row_pl.Shipment_Date;
                row.Shipment_DateSpecified = true;
                row.Variant_Code = row_pl.Variant_Code;
                row.Reference_PL_Entry_No = master_entry;
                row.Reference_PL_Entry_NoSpecified = true;
                Insert(ref row);
                //if (row_carton == null)
                throw new Exception(string.Format("Weight request has been submitted. Please refresh data in weighing machine pc."));
            }
            else
            {

                WS_WH_ItemPick row_exist = Obj.GetItemPickByCartonNo(master_entry, row.Carton_No);
                if (row_exist != null) throw new Exception("Carton already exist.");

                PalletDetailBiz ObjPD = new PalletDetailBiz(_Company, _Username, _Password);
                WS_Pallet_Detail rowPD = ObjPD.GetPallet(row.Carton_No);
                if (rowPD != null)
                {
                    if (rowPD.Wh_Lane_No == null) throw new Exception("Lane no. is required.");

                    PalletStatusBiz ObjPallet = new PalletStatusBiz(_Company, _Username, _Password);
                    WS_Pallet_Status rowPS = ObjPallet.GetPallet(rowPD.Nav_Pallet_No);
                    if (rowPS != null)
                    {
                        row.WH_Lane_No = rowPS.Wh_Lane_No;
                        row.Lot_No = rowPS.Lot_No;
                        row.Location_Code = rowPS.Location_Code;
                    }
                    else
                    {
                        row.WH_Lane_No = rowPD.Wh_Lane_No;
                        row.Lot_No = rowPD.Lot_No;
                        row.Location_Code = row_pl.Location_Code;
                    }
                }
                else
                {
                    if (row_pl.Wh_Lane_No == null) throw new Exception("Lane no. is required.");
                    row.WH_Lane_No = row_pl.Wh_Lane_No;
                    row.Lot_No = row_pl.Lot_No;
                    row.Location_Code = row_pl.Location_Code;
                }
                if (!row.WH_Lane_No.Equals(row_pl.Wh_Lane_No) || !row.Lot_No.Equals(row_pl.Lot_No))
                {
                    int entryno = CreateNewPickListRow(row_pl, row);
                    row.Pick_List_Entry_No = entryno;
                }
                row.Item_No = row_pl.Item_No;
                row.Source_Doc_No = row_pl.Source_Doc_No;
                row.Source_Doc_type = (AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type)Enum.Parse(typeof(AsteriskSnorrefood.Service.WS_ItemPickInsert_Service.Source_Doc_type), row_pl.Source_Doc_type.ToString());
                row.Source_Doc_typeSpecified = true;
                row.Pick_List_Entry_NoSpecified = true;
                row.Source_Line_No = row_pl.Source_Line_No;
                row.Source_Line_NoSpecified = true;
                row.Shipment_Date = row_pl.Shipment_Date;
                row.Shipment_DateSpecified = true;
                row.Variant_Code = row_pl.Variant_Code;
                row.Reference_PL_Entry_No = master_entry;
                row.Reference_PL_Entry_NoSpecified = true;
                Insert(ref row);
            }
            //row_pl.Pick_List_Entry_No = master_entry; 
        }

    }
}
