using System.Collections.Generic;
using System.Threading.Tasks;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Security.Domain;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Subida a SAP
        bool LoadSapNew(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb);
        bool LoadSap(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb);
        Task<bool> LoadSapDemo(SecUserSAPCE userSAP, FrzReceptionFrozenSapCE alb);
        Task<bool> CancelPurchaseDeliveryNotesDemo(SecUserSAPCE userSAP, int? DocEntry);
        Task<bool> CancelInventoryGenEntriesDemo(SecUserSAPCE userSAP, int? DocEntry);
        #endregion


        #region Obtener la lista de precios para subida a SAP
        List<FrzReceptionFrozenPriceSapCE> FrzReceptionFrozen_ListPriceSap();
        #endregion

        #region Obtener los precios de SunExpert
        List<FrzPriceCE> FrzRecepcionFrozen_LoadPrice(FrzPriceLoadFilter filter);
        #endregion


        #region Obtener el precio especifico mediante la lista de precios seleccionada
        FrzReceptionFreshPriceCESAP FrzReceptionFresh_GetPrice(FrzReceptionFreshPriceCESAP obj);
        #endregion


        #region Guardar la subida a SAP y actualizar el estado de la recepcion
        FrzReceptionFrozenUploadSap FrzReceptionFresh_SaveUploadSap(FrzReceptionFrozenUploadSap obj);
        #endregion

        #region buscar recepcion guardada a subir a SAP por id
        FrzReceptionFrozenUploadSapCE FrzReceptionFrozenSap_SearchByRcfID(FrzReceptionFrozenUploadSapCE obj);
        #endregion

        #region Obtener los kg por Calibres
        List<FrzReceptionFrozenCaliberUploadSapCE> FrzReceptionCaliberSap_S(FrzReceptionFrozenCaliberUploadSapCE obj);
        #endregion

        #region Editar los Kg por Calibres
        List<FrzReceptionFrozenCaliberUploadSap> FrzReceptionCaliberSap_U(List<FrzReceptionFrozenCaliberUploadSap> obj);
        #endregion

        #region Unir lotes de transferencia
        void FrzJoinLotTransferReception_I(FrzJoinLotTransferReceptionCE obj);
        #endregion

        FrzReceptionFrozenSapCE FrzverifLoadsap(FrzReceptionFrozenSapCE alb);

    }
}
