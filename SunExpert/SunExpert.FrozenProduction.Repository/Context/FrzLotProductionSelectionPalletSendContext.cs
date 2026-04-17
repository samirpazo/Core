using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send(FrzLotProductionSelectionPalletSend obj)
        {

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzLotProductionSelectionPalletSend_I"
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
                    , SqlHelper.SqlParameter("TypeCategoryFrozen", obj.TypeCategoryFrozen)
                //, SqlHelper.SqlParameter("IsConditioned", obj.IsConditioned)
                );

            //SqlHelper.ExecuteSqlCommand(this
            //    , "FrzLotProductionSelectionPalletSend_I"
            //    , SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen)
            //    , SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory)
            //    , SqlHelper.SqlParameter("LlpQuantityJaba", obj.LlpQuantityJaba)
            //    , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
            //    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            //    , SqlHelper.SqlParameter("LlpWeight", obj.LlpWeight)
            //    , SqlHelper.SqlParameter("FtsID", obj.FtsID)
            //    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
            //    , SqlHelper.SqlParameter("PrsID", obj.PrsID)
            //    , SqlHelper.SqlParameter("xLlpID", obj.LlpID)
            //    , SqlHelper.SqlParameter("TypePalletMate", obj.TypePalletMate)
            //);

            return ObjContext.Translate<FrzLotProductionSelectionPalletSend>(reader).FirstOrDefault();

        }

        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_U(FrzLotProductionSelectionPalletSend obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "FrzLotProductionSelectionPalletSend_U"
                , SqlHelper.SqlParameter("LlpID", obj.LlpID)
                , SqlHelper.SqlParameter("LlpWeight", obj.LlpWeight)
                , SqlHelper.SqlParameter("FtsID", obj.FtsID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            return null;
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_S(
            FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProductionSelectionPalletSend_S"
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("PrfYuliano", obj.PrfYuliano)
                , SqlHelper.SqlParameter("xList", obj.xList)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)

            );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }


        public DataTableAdapter FrzLotProductionSelectionPalletSend_PrintQR(DataTableRequest dt)
        {
            FrzLotProductionSelectionPalletSendFilter obj = dt.GetFilter<FrzLotProductionSelectionPalletSendFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProductionSelectionPalletSendPrintQR_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzLotProductionSelectionPalletSendPrintQrCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletSendPrintQrCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzLotProductionSelectionPalletSend_list(FrzLotProductionSelectionPalletSendFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProductionSelectionPalletSendPrintQR_list"

                , SqlHelper.SqlParameter("StatusMaduration", obj.StatusMaduration)
                , SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("Search", obj.Search)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzLotProductionSelectionPalletSendPrintQrCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletSendPrintQrCE>(reader).ToList();


            return list;
        }

        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> FrzLotProductionSelectionPalletSendDetail_PrintQR(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSendPrintQR_S",
                    SqlHelper.SqlParameter("LlpID", LlpID)
                );

            List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletSendDetailPrintQRCE>(reader).ToList();

            return list;
        }


        public List<LotProductionSelectPalletDetails_PrintQRCE> FrzLotProductionSelectionPalletDetails_PrintQR(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletsPrintQR_Details_S",
                    SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<LotProductionSelectPalletDetails_PrintQRCE>(reader).ToList();
        }


        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_SearchByLlpID(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_SearchByLlpID",
                    SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).FirstOrDefault();
        }

        #region Lot Production Calibrated - transferir Pallet
        public FrzLotProductionSelectionPalletTransfer PrfLotProdSelectionPalletTransfer_I(FrzLotProductionSelectionPalletTransfer obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfLotProdSelectionPalletTransfer_I"
                , SqlHelper.SqlParameter("LlpID", obj.LlpID)
                , SqlHelper.SqlParameter("TypeDestinyOld", obj.TypeDestinyOld)
                , SqlHelper.SqlParameter("TypeDestinyNew", obj.TypeDestinyNew)
                , SqlHelper.SqlParameter("LptObservations", obj.LptObservations)
                , SqlHelper.SqlParameter("SecStatus", obj.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
            );

            return null;

        }
        #endregion

        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionKG_L(FrzLotProdSelectionFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProdSelectionKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialCal", obj.cDateInitialCal)
                , SqlHelper.SqlParameter("cDateFinCal", obj.cDateFinCal)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDCal", obj.TrnIDCal)
            );

            return ObjContext.Translate<FrzLotProdSelectionKGCE>(reader).ToList();
        }
        #endregion


        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado mermas
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionDecreaseKG_L(FrzLotProdSelectionFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProdSelectionDecreaseKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialCal", obj.cDateInitialCal)
                , SqlHelper.SqlParameter("cDateFinCal", obj.cDateFinCal)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDCal", obj.TrnIDCal)
            );

            return ObjContext.Translate<FrzLotProdSelectionKGCE>(reader).ToList();
        }
        #endregion

        #region Lot Production Supply - Paginated
        public DataTableAdapter FrzLotProdSelection_P(DataTableRequest dt)
        {

            FrzLotProdSelectionFilter obj = dt.GetFilter<FrzLotProdSelectionFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProdSelection_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("xDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("xDateFinal", obj.cDateFin)
                , SqlHelper.SqlParameter("filterAll", obj.filterAll)
                , SqlHelper.SqlParameter("filterClose", obj.filterClose)
                , SqlHelper.SqlParameter("PrfID", obj.PrfID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzLotProdSelectionSupplyCE> list = ObjContext.Translate<FrzLotProdSelectionSupplyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion



        #region Lista de pallets creados a partir de particiones o uniones
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPalletPartJoin()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_ListPalletPartJoin"
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }
        #endregion



        #region Seguimiento de donde vino el pallet
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_TrackingInformation(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_TrackingInformation",
                    SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }
        #endregion


        #region Buscar pallet donde esta el pallet en ambiente, tunel, camara o californiano
        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_FindLocation(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_FindLocation",
                    SqlHelper.SqlParameter("LlpID", LlpID)
                );
            FrzLotProductionSelectionPalletSendCE objt = ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).FirstOrDefault();
            return objt;
        }
        #endregion


        #region Cancelar ingresos a camaras
        public void FrzLotProductionSelectionPalletSend_CancelMaturation(FrzLotProductionSelectionPalletSendFilter obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this
                    , "FrzLotProductionSelectionPalletSend_CancelMaturation"
                    , SqlHelper.SqlParameter("LlpIDs", obj.LlpIDs)
                );

        }
        #endregion
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getweighttypeselection(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_Getweighttypeselection"
                //SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }

        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getstateproccess(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_Getweightstateprocess"
                //SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }

        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightSiseFruit(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_GetweightSiseFruit"
                //SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightVariaty(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzLotProductionSelectionPalletSend_GetweightVariaty"
                //SqlHelper.SqlParameter("LlpID", LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }
    }
}
