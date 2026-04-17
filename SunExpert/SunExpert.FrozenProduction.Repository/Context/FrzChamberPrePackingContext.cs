using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_List(FrzChamberPrePackingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzChamberPrePacking_List"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );
            List<FrzChamberPrePackingCE> ListPrePacking = ObjContext.Translate<FrzChamberPrePackingCE>(reader).ToList();
            foreach (var item in ListPrePacking)
            {
                item.ListPackingDetails = getPrePackingDetail(item, 0);
            }
            return ListPrePacking;
        }

        private List<FrzChamberPrePackingDetailCE> getPrePackingDetail(FrzChamberPrePackingCE item, int isPrePiscking = 0)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePackingDetail_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              , SqlHelper.SqlParameter("isPrePiscking", isPrePiscking)
              );

            return ObjContext.Translate<FrzChamberPrePackingDetailCE>(reader).ToList();
        }

        public DataTableAdapter FrzChamberPrePacking_RPTEX(DataTableRequest dt)
        {
            FrzChamberPrePackingCE abb = dt.GetFilter<FrzChamberPrePackingCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzChamberPrePacking_RPTEX"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("CumID", abb.CumID)
                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd)
                , SqlHelper.SqlParameter("TypePacking", abb.TypePacking)
                , SqlHelper.SqlParameter("TypeCut", abb.TypeCut));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberPrePackingCE> list = ObjContext.Translate<FrzChamberPrePackingCE>(reader).ToList();
            foreach (var item in list)
            {
                item.ListPackingDetails = getPrePackingDetail(item);
                item.ListClient = getListClients(item);
            }

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        private List<FrzChamberPrePackingCustomersCE> getListClients(FrzChamberPrePackingCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePackingCustomers_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              );

            return ObjContext.Translate<FrzChamberPrePackingCustomersCE>(reader).ToList();
        }

        public List<FrzChamberPrePackingDetailCE> FrzChamberPrePackingDetail_List(FrzChamberPrePackingDetailCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePackingDetail_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              );

            return ObjContext.Translate<FrzChamberPrePackingDetailCE>(reader).ToList();
        }

        public List<FrzChamberPrePackingDetailCE> ResumenDetail_List(FrzChamberPrePackingCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberResumenDetail_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              );

            return ObjContext.Translate<FrzChamberPrePackingDetailCE>(reader).ToList();
        }

        public FrzChamberIncomePalletCE FrzChamberPrePackingDetail_Agrupar(FrzChamberIncomePalletCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FRZ_Chamber_GroupPallet_Picking"
              , SqlHelper.SqlParameter("PalletGroupIDS", item.PalletGroupIDS)
              , SqlHelper.SqlParameter("NumberBoxes", item.NumberBoxes)
              , SqlHelper.SqlParameter("WeightNetBoxes", item.WeightNetBoxes)
              , SqlHelper.SqlParameter("CdtID", item.CdtID)
              , SqlHelper.SqlParameter("SideID", item.SideID)
              , SqlHelper.SqlParameter("NumberLanes", item.NumberLanes)
              , SqlHelper.SqlParameter("NumberLevels", item.NumberLevels)
              , SqlHelper.SqlParameter("PositionsLeve", item.PositionsLeve)
              , SqlHelper.SqlParameter("UsrCreateID", item.UsrCreateID)
              , SqlHelper.SqlParameter("PalletLocation", item.PalletLocation)
              , SqlHelper.SqlParameter("CppID", item.CppID)
              );

            item.ChgID = (int)ObjContext.Translate<decimal>(reader).FirstOrDefault();
            return item;
        }

        public List<GenCampaignAreaCE> FrzChamberPrePacking_GetCampaigns(FrzChamberIncomePalletCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePacking_GetCampaigns"
              //, SqlHelper.SqlParameter("CppID", item.CppID)
              );

            return ObjContext.Translate<GenCampaignAreaCE>(reader).ToList();
        }

        //lISTADO DE ITEMS PARA REALIZAR EL PICKING NO DEBE REGRESAR ITEM SI YA SE HIZO EL PICKIN 
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPicking(FrzChamberPrePackingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzChamberPrePacking_List"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               , SqlHelper.SqlParameter("CumID", obj.CumID)
               , SqlHelper.SqlParameter("TypePacking", obj.TypePacking)
               , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
               );
            List<FrzChamberPrePackingCE> ListPrePacking = ObjContext.Translate<FrzChamberPrePackingCE>(reader).ToList();
            foreach (var item in ListPrePacking)
            {
                item.ListPackingDetails = getPrePackingDetail(item, 0);
            }
            return ListPrePacking;
        }

        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_ListPickingDispatch(FrzChamberPrePackingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzChamberPrePackingDispatch_List"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               , SqlHelper.SqlParameter("CumID", obj.CumID)
               , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
               , SqlHelper.SqlParameter("TypePacking", obj.TypePacking)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );
            List<FrzChamberPrePackingCE> ListPrePacking = ObjContext.Translate<FrzChamberPrePackingCE>(reader).ToList();
            foreach (var item in ListPrePacking)
            {
                item.ListPackingDetails = getPrePackingDetailDispatch(item, 0);
            }

            foreach (var item in ListPrePacking)
            {
                item.ChamberGuide = ReturnGuideCreate(item.CppID);
            }

            return ListPrePacking;
        }

        private FrzChamberPrePackingDispatchCE ReturnGuideCreate(int CppID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzChamberPrePackingDispatch_ID"
                , SqlHelper.SqlParameter("CppID", CppID));

            return ObjContext.Translate<FrzChamberPrePackingDispatchCE>(reader).FirstOrDefault();
        }

        private List<FrzChamberPrePackingDetailCE> getPrePackingDetailDispatch(FrzChamberPrePackingCE item, int isPrePiscking = 0)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePackingDetailDispatch_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              , SqlHelper.SqlParameter("isPrePiscking", 1)
              );

            return ObjContext.Translate<FrzChamberPrePackingDetailCE>(reader).ToList();
        }

        public FrzChamberIncomePalletDetailCE FrzChamberPrePackingDetail_AgruparDetail(FrzChamberIncomePalletDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FRZ_Chamber_GroupPallet_PickingDetail"
              , SqlHelper.SqlParameter("ChgID", obj.ChgID)
              , SqlHelper.SqlParameter("CipID", obj.CipID)
              , SqlHelper.SqlParameter("CidID", obj.CidID)
              , SqlHelper.SqlParameter("TotalBox", obj.TotalBox)
              , SqlHelper.SqlParameter("TotalBagWeight", obj.TotalBagWeight)
              , SqlHelper.SqlParameter("CpdID", obj.CpdID)
              );

            return ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).FirstOrDefault();

        }
    }
}
