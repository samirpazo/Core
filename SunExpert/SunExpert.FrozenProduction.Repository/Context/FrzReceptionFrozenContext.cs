using System;
using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {


        #region Obtener los precios para subida a SAP desde SunExpert
        public List<FrzPriceCE> FrzReceptionFrozen_LoadPrice(FrzPriceLoadFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfAlbaran_LoadPrice",
                    SqlHelper.SqlParameter("RcfID", filter.RcfID),
                    SqlHelper.SqlParameter("IsDiscart", filter.IsDiscart)
                );

            return ObjContext.Translate<FrzPriceCE>(reader).ToList();
        }
        #endregion

        #region Obtener la lista de precios para subida a SAP
        public List<FrzReceptionFrozenPriceSapCE> FrzReceptionFrozen_ListPriceSap()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzReceptionFrozen_ListPriceSap"
                );

            return ObjContext.Translate<FrzReceptionFrozenPriceSapCE>(reader).ToList();
        }
        #endregion


        #region Obtener el precio especifico mediante la lista de precios seleccionada
        public FrzReceptionFreshPriceCESAP FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzReceptionFresh_GetPrice",
                    SqlHelper.SqlParameter("PriceList", obj.PriceList),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("VrtID", obj.VrtID)
                );

            return ObjContext.Translate<FrzReceptionFreshPriceCESAP>(reader).FirstOrDefault();
        }
        #endregion

        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        public FrzReceptionFrozenUploadSapCE FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzReceptionFrozenSap_I"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("RfsDocumentDate", obj.RfsDocumentDate)
                    , SqlHelper.SqlParameter("TypeEntryDocument", obj.TypeEntryDocument)
                    , SqlHelper.SqlParameter("RfsSerie", obj.RfsSerie)
                    , SqlHelper.SqlParameter("RfsIssue", obj.RfsIssue)
                    , SqlHelper.SqlParameter("RfsIgv", obj.RfsIgv)
                    , SqlHelper.SqlParameter("TypeWeight", obj.TypeWeight)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );

            return obj;

        }
        #endregion


        #region buscar recepcion guardada a subir a SAP por id
        public FrzReceptionFrozenUploadSapCE FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader
                (
                    this
                    , "FrzReceptionFrozenSap_SearchByRcfID"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                );

            return ObjContext.Translate<FrzReceptionFrozenUploadSapCE>(reader).FirstOrDefault();
        }
        #endregion

        public List<FrzReceptionFrozenCaliberUploadSapCE> FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader
                (
                    this
                    , "FrzReceptionCaliberSap_S"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            return ObjContext.Translate<FrzReceptionFrozenCaliberUploadSapCE>(reader).ToList();
        }

        #region Actualizar estado sap subido
        public void FrzReceptionFrozenSap_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                this
                    , "FrzReceptionFrozenSap_SaveUploadSap"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("DocEntry", obj.DocEntry)
                    , SqlHelper.SqlParameter("DocNum", obj.DocNum)
                    , SqlHelper.SqlParameter("TypeEntryDocumentSap", obj.TypeEntryDocumentSap)
                );
        }
        #endregion

        #region Unir lotes de transferencia
        public void FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzJoinLotTransferReception_I",
                    SqlHelper.SqlParameter("RcfIDs", obj.RcfIDs),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("RcfWeightParent", obj.RcfWeightParent),
                    SqlHelper.SqlParameter("RcfAmountParent", obj.RcfAmountParent),
                    SqlHelper.SqlParameter("RcfHarvestGuide", obj.RcfHarvestGuide),
                    SqlHelper.SqlParameter("TypeJoin", obj.TypeJoin),
                    SqlHelper.SqlParameter("FltID", obj.FltID),
                    SqlHelper.SqlParameter("FagID", obj.FagID),
                    SqlHelper.SqlParameter("PrdID", obj.PrdID)

                );

        }
        #endregion

        public FrzReceptionFrozenSapCE FrzverifLoadsap(FrzReceptionFrozenSapCE alb)
        {
            var reader = SqlHelper.ExecuteDataReader
                (
                    this
                    , "FrzReceptionFresh_verifLoadsap"
                    , SqlHelper.SqlParameter("RcfID", alb.RcfID)
                    , SqlHelper.SqlParameter("RcfStatusSap", alb.RcfStatusSap)
                );

            return ObjContext.Translate<FrzReceptionFrozenSapCE>(reader).FirstOrDefault();
        }
        public FrzTypeChange FrzGetTypeChange(DateTime DateDocument)
        {
            var reader = SqlHelper.ExecuteDataReader
                (
                    this
                    , "FrzGetTypeChange"
                    , SqlHelper.SqlParameter("DateDocument", DateDocument)
                );

            return ObjContext.Translate<FrzTypeChange>(reader).FirstOrDefault();
        }
    }
}
