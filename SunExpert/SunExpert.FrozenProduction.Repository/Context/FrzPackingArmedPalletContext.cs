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
        public DataTableAdapter FrzPackingArmedPallet_P(DataTableRequest dt)
        {
            FrzPackingArmedPalletCE ap = dt.GetFilter<FrzPackingArmedPalletCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingArmedPallet_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("DateBegin", ap.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", ap.DateEnd)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingArmedPalletCE> list = ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_List(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedPallet_L"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );


            List<FrzPackingArmedPalletCE> list = ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();
            foreach (FrzPackingArmedPalletCE frz in list)
            {
                List<FrzPackingArmedPalletDetailCE> detail = FrzPackingArmedPalletDetail_getID(frz.PapID);
                if (detail != null)
                {
                    frz.palletDetails = detail;
                }
            }
            return list;
        }


        public List<FrzPackingArmedPalletDetailCE> FrzPackingArmedPalletDetail_getID(int papID)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedPalletDetail_getID"
               , SqlHelper.SqlParameter("papID", papID)
               );


            return ObjContext.Translate<FrzPackingArmedPalletDetailCE>(reader).ToList();
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPalletDetail_LD(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
            , "FrzPackingArmedPalletDetail_getID"
               , SqlHelper.SqlParameter("PapID", obj.PapID)
               );


            return ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_GetQr(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
           , "FrzPackingArmedPallet_GetQr"
           , SqlHelper.SqlParameter("PapID", obj.PapID)

           );

            return ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_Send_GetQr(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingArmedPallet_Send_GetQr"
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            return ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();

        }


        public int FrzPackingArmedPallet_G(int PapID, int CumID, int NumberBoxes, int TypePacking, decimal WeightNetBoxes, int UsrUpdateID, int UsrCreateID, int TypeCultive, int VrtID, string PalletGroupIDDetail)
        //public FrzPackingArmedPalletCE FrzPackingArmedPallet_G(FrzPackingArmedPalletCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingArmedPallet_G"
                    , SqlHelper.SqlParameter("PapID", PapID)
                    , SqlHelper.SqlParameter("CumID", CumID)
                    , SqlHelper.SqlParameter("NumberBoxes", NumberBoxes)
                    , SqlHelper.SqlParameter("TypePacking", TypePacking)
                    , SqlHelper.SqlParameter("WeightNetBoxes", WeightNetBoxes)
                    /*, SqlHelper.SqlParameter("PalletGroupID",obj. PalletGroupID)*/
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                    , SqlHelper.SqlParameter("TypeCultive", TypeCultive)
                    , SqlHelper.SqlParameter("VrtID", VrtID)
                    , SqlHelper.SqlParameter("PalletGroupIDDetail", PalletGroupIDDetail)


                );
            return 0;
        }

        public List<FrzPackingArmedPalletCE> FrzPackingArmedPallet_CodeGroupPallet(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingArmedPallet_CodeGroupPallet"
            );

            return ObjContext.Translate<FrzPackingArmedPalletCE>(reader).ToList();

        }

        public List<GenCampaignAreaCE> FrzPackingArmedPallet_getCampaignArea(FrzPackingArmedPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPackingArmedPallet_getCampaignArea"
            );

            return ObjContext.Translate<GenCampaignAreaCE>(reader).ToList();

        }

        public FrzPackingArmedBoxDetailCE frzUpdateArmedBoxDetail(int PxdID, int TotalBox, int delete)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "frzUpdateArmedBoxDetail_U"
               , SqlHelper.SqlParameter("PxdID", PxdID)
               , SqlHelper.SqlParameter("TotalBox", TotalBox)
               , SqlHelper.SqlParameter("delete", delete)
           );

            return ObjContext.Translate<FrzPackingArmedBoxDetailCE>(reader).FirstOrDefault();
        }

    }
}
