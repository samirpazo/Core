using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzCtnPalletsDiscartLotDetail_P(DataTableRequest dt)
        {
            FrzProcessSamplingCE obj = dt.GetFilter<FrzProcessSamplingCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnPalletsDiscartLotDetail_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                /* , SqlHelper.SqlParameter("DtbID", obj.DtbID)*/
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)


            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzProcessSamplingCE> list = ObjContext.Translate<FrzProcessSamplingCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #region armar pallets de descarte
        public List<FrzProcessSamplingCE> FrzCtnProcessSamplingJabas_S(FrzProcessSamplingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnProcessSamplingJabas_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<FrzProcessSamplingCE>(reader).ToList();
        }
        #endregion


        public int FrzCtnPalletsDiscartLot_I(FrzCtnPalletsDiscartLotCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLot_I"


                    , SqlHelper.SqlParameter("TypePallet", obj.TypePallet)
                    , SqlHelper.SqlParameter("PdlTypeDiscart", obj.PdlTypeDiscart)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzCtnPalletsDiscartLot_L(FrzCtnPalletsDiscartLotCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnPalletsDiscartLot_L"
               );

            return ObjContext.Translate<FrzCtnPalletsDiscartLotCE>(reader).ToList();
        }

        public int FrzCtnPalletsDiscartLot_DLT(FrzCtnPalletsDiscartLotCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLot_DLT"
                    , SqlHelper.SqlParameter("PdlID", obj.PdlID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        public int FrzCtnPalletsDiscartLotDetail_I_VP(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLotDetail_I_VP"


                    , SqlHelper.SqlParameter("DldQuantityJaba", obj.DldQuantityJaba)
                    , SqlHelper.SqlParameter("DldWeightPalletGross", obj.DldWeightPalletGross)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("PcsID", obj.PcsID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }


        public int FrzCtnPalletsDiscartLotDetail_I_CORK(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLotDetail_I_CORK"


                    , SqlHelper.SqlParameter("DldQuantityJaba", obj.DldQuantityJaba)
                    , SqlHelper.SqlParameter("DldWeightPalletGross", obj.DldWeightPalletGross)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("PcsID", obj.PcsID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzCtnDetailsPaelletsDiscart(FrzCtnPalletsDiscartLotCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnDetailsPaelletsDiscart"
               , SqlHelper.SqlParameter("PdlID", obj.PdlID)
               );

            return ObjContext.Translate<FrzCtnPalletsDiscartLotCE>(reader).ToList();
        }

        public List<FrzCtnPalletsDiscartLotCE> FrzSavePalletMaturation_Count(FrzCtnPalletsDiscartLotCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzSavePalletMaturation_Count"
               , SqlHelper.SqlParameter("PdlID", obj.PdlID)
               );

            return ObjContext.Translate<FrzCtnPalletsDiscartLotCE>(reader).ToList();
        }

        public int FrzCtnPalletsDiscartLot_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLot_U"


                    , SqlHelper.SqlParameter("PdlID", obj.PdlID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );


            return 0;
        }

        public int FrzCtnPalletsDiscartLotDetail_U(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLotDetail_U"
                    , SqlHelper.SqlParameter("DldID", obj.DldID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        /*public int FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnPalletsDiscartLotDetailPrintQR_S"
                    , SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );
            return 0;
        }*/


        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailPrintQR_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCtnPalletsDiscartLotDetailPrintQR_S",
                    SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );

            List<FrzCtnPalletsDiscartLotDetailCE> list = ObjContext.Translate<FrzCtnPalletsDiscartLotDetailCE>(reader).ToList();

            return list;
        }


        public List<FrzCtnPalletsDiscartLotDetailCE> FrzCtnPalletsDiscartLotDetailSend_S(FrzCtnPalletsDiscartLotDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCtnPalletsDiscartLotDetailSend_S"
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
            );

            return ObjContext.Translate<FrzCtnPalletsDiscartLotDetailCE>(reader).ToList();
        }


        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send_Conditioned(FrzLotProductionSelectionPalletSend obj)
        {

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzLotProductionSelectionPalletSend_I_Conditioned"
                    , SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen)
                    , SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory)
                    , SqlHelper.SqlParameter("LlpQuantityJaba", obj.LlpQuantityJaba)
                    , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("LlpWeight", obj.LlpWeight)
                    , SqlHelper.SqlParameter("LlpWeightOriginalNet", obj.LlpWeightOriginalNet)
                    , SqlHelper.SqlParameter("LlpWeightOriginalGross", obj.LlpWeightOriginalGross)
                    , SqlHelper.SqlParameter("FtsID", obj.FtsID)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                    , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                    , SqlHelper.SqlParameter("xLlpID", obj.LlpID)
                    , SqlHelper.SqlParameter("TypePalletMate", obj.TypePalletMate)
                    , SqlHelper.SqlParameter("LlpOriginStage", obj.LlpOriginStage)
                    , SqlHelper.SqlParameter("IsConditioned", obj.IsConditioned)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSend>(reader).FirstOrDefault();

        }




    }
}
