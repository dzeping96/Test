using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AsteriskSnorrefood.Service
{
    public class CodeUnitBiz : BaseService<WS_SF_CU_Functions_Service.WS_SF_CU_Functions>
    {
        private WS_SF_CU_Functions_Service.WS_SF_CU_Functions svc;
        private const string extension = "Codeunit/WS_SF_CU_Functions";
        public CodeUnitBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public void CreateCartonRequst(string wo_no,int line_no,string lot_no)
        { 
              svc.CreatePackingRec(wo_no, line_no, lot_no,false);
        }

        public void CompletePacking(string carton_no, decimal wt)
        {
            svc.CompletedPacking(carton_no, wt);
        }
        public void UpdateSOWeight(string doctype,string docNo,int line_no, decimal wt,decimal no_of_fish,DateTime best_before)
        {
            svc.UpdateSOWeight(doctype,docNo, line_no, wt, no_of_fish, best_before);
        }
        public void DeleteCarton(string docType, string docNo, int line_no, int detail_no)
        {
            svc.DeleteWeightDetailCarton(docType, docNo, line_no, detail_no);
        }
    }

    public class CodeUnitStockCountBiz : BaseService<WS_StockCount_Functions_Service.WS_StockCount_Functions>
    {
        private WS_StockCount_Functions_Service.WS_StockCount_Functions svc;
        private const string extension = "Codeunit/WS_StockCount_Functions";
        public CodeUnitStockCountBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public string GetStockTakeDoc(string user, DateTime date)
        {
            return svc.GetStockTakeDoc(user, date);
        }
        public void ValidateLaneNo(string lane)
        {
              svc.ValidateLaneNo(lane);
        }
    }
    public class CodeUnitPO_IntegrationBiz : BaseService<WS_CU_PO_Integration_Service.WS_CU_PO_Integration>
    {
        private WS_CU_PO_Integration_Service.WS_CU_PO_Integration svc;
        private const string extension = "Codeunit/WS_CU_PO_Integration";
        public CodeUnitPO_IntegrationBiz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public void GenPdtPallet(string PO_No, string Item_No,ref int Item_Pallet,ref string Nav_Pallet)
        {
              svc.GenPdtPallet(PO_No, Item_No, ref Item_Pallet,ref Nav_Pallet);
        }
    }

    public class CodeUnit_Aio_Management_Biz : BaseService<WS_CU_AIO_Mgt_Service.WS_CU_AIO_Mgt>
    {
        private WS_CU_AIO_Mgt_Service.WS_CU_AIO_Mgt svc;
        private const string extension = "Codeunit/WS_CU_AIO_Mgt";
        public CodeUnit_Aio_Management_Biz(string company, string username, string password)
        {
            svc = GetService(extension, company, username, password);
        }

        public void VerifyCarton(string packing_list_no,  int pallet_no,  string carton_no,bool picked_by_pallet)
        {
            svc.VerifyCarton(packing_list_no, pallet_no, carton_no,picked_by_pallet);
        }
        public void CreatePackingPallet(string packing_list_no, int pallet_no)
        {
            svc.CreatePackingPallet(packing_list_no, pallet_no);
        }
    }
}
