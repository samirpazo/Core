using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Obtener los precios para subida a SAP desde SunExpert
        public List<FrzPriceCE> FrzReceptionFrozen_LoadPrice(FrzPriceLoadFilter filter)
        {
            return _DbContext.FrzReceptionFrozen_LoadPrice(filter);
        }
        #endregion

        #region Obtener la lista de precios para subida a SAP
        public List<FrzReceptionFrozenPriceSapCE> FrzReceptionFrozen_ListPriceSap()
        {
            return _DbContext.FrzReceptionFrozen_ListPriceSap();
        }
        #endregion


        #region Obtener el precio especifico mediante la lista de precios seleccionada
        public FrzReceptionFreshPriceCESAP FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj)
        {
            return _DbContext.FrzReceptionFresh_GetPrice(obj);
        }
        #endregion


        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        public FrzReceptionFrozenUploadSapCE FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj)
        {
            return _DbContext.FrzReceptionFresh_SaveUploadSap(obj);
        }
        #endregion


        #region buscar recepcion guardada a subir a SAP por id
        public FrzReceptionFrozenUploadSapCE FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj)
        {
            return _DbContext.FrzReceptionFrozenSap_SearchByRcfID(obj);
        }
        #endregion

        #region Obtener los kg por Calibres
        public List<FrzReceptionFrozenCaliberUploadSapCE> FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj)
        {
            return _DbContext.FrzReceptionCaliberSap_S(obj);
        }
        #endregion

        #region Actualizar estado sap subido
        public void FrzReceptionFrozenSap_SaveUploadSap(FrzReceptionFrozenUploadSapCE obj)
        {
            _DbContext.FrzReceptionFrozenSap_SaveUploadSap(obj);
        }
        #endregion


        #region Unir lotes de transferencia
        public void FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj)
        {
            _DbContext.FrzJoinLotTransferReception_I(obj);

        }
        #endregion

        public FrzReceptionFrozenSapCE FrzverifLoadsap(FrzReceptionFrozenSapCE alb)
        {
            return _DbContext.FrzverifLoadsap(alb);
        }

        public FrzTypeChange FrzGetTypeChange(DateTime DateDocument)
        {
            return _DbContext.FrzGetTypeChange(DateDocument);
        }
    }
}
