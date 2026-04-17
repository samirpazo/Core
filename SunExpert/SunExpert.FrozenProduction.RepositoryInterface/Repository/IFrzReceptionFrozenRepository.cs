using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        #region Obtener los precios para subida a SAP desde SunExpert
        List<FrzPriceCE> FrzReceptionFrozen_LoadPrice(FrzPriceLoadFilter filter);
        #endregion


        #region Obtener la lista de precios para subida a SAP
        List<FrzReceptionFrozenPriceSapCE> FrzReceptionFrozen_ListPriceSap();
        #endregion


        #region Obtener el precio especifico mediante la lista de precios seleccionada
        FrzReceptionFreshPriceCESAP FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj);
        #endregion


        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        FrzReceptionFrozenUploadSapCE FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj);
        #endregion


        #region buscar recepcion guardada a subir a SAP por id
        FrzReceptionFrozenUploadSapCE FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj);
        #endregion

        #region Obtener los kg por Calibres
        List<FrzReceptionFrozenCaliberUploadSapCE> FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj);
        #endregion

        #region Actualizar estado sap subido
        void FrzReceptionFrozenSap_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj);
        #endregion


        #region Unir lotes de transferencia
        void FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj);
        #endregion


        FrzReceptionFrozenSapCE FrzverifLoadsap(FrzReceptionFrozenSapCE alb);
        FrzTypeChange FrzGetTypeChange(DateTime DateDocument);
    }
}
