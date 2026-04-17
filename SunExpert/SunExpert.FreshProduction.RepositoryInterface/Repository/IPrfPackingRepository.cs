using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Packing - Cargar Clientes
        List<PrfPackingCustomerCE___> PrfPackingCustomer_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Cargar Orden de Produccion
        List<PrfPackingOrderProductionCE___> PrfPackingOrderProduction_S(PrfPackingFilter obj);
        #endregion


        //******************************** ||| ** ||| ***********************************************

        #region Packing - Cargar Lote de Produccion
        List<PrfPackingLotProductionCE> PrfPackingLotProduction_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Cargar Nro Pedido
        List<PrfPackingOrderCE> PrfPackingOrder_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Paginated
        DataTableAdapter PrfPacking_P(DataTableRequest dt);
        #endregion

        #region Packing - Search
        List<PrfPackingSearchCE> PrfPackingSearch_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Search Parihuela
        List<PrfPackingStretcherCE> PrfPackingStretcher_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Detail
        List<PrfPackingDetailCE> PrfPackingDetail_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Actualizar estado subida a sap
        void PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction);
        #endregion

        #region RE - Packing - Search
        List<PrfPackingCE> PrfREPackingSearch_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Ocultar Parihuela
        void PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int UsrUpdateID);
        #endregion

        void PrfPacking_ShipmentDetail_U(int PltID, int UsrCreateID);
        List<PrfPackingCE> PrfPacking_L(byte TypeDestinity);
        List<PrfPackingCE> PrfPackingValidateSAP(int pltID);
        List<PrfPackingDetailCE> SearchLotsUsed(PrfPackingCE obj);

        void PrfSapServiceLayer(PrfSAPServiceLayer objSAP);

        #region Actualizar OrdID en PrfPallet
        void PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD);
        PrfPackingCE PrfPacking_syncSap(PrfPackingCE obj);
        #endregion

        PrfPackingSAP PrfPackingValidationSAP(PrfPackingSAP obj);
        int GetDocEntryInventoryGenExit(int baseEntry);
        int GetDocEntryInventoryGenEntry(int baseEntry);

        // SAP Progress Tracking
        PrfPackingSAPProgress GetSAPProgressWithLock(string pltID);
        void SaveSAPProgress(PrfPackingSAPProgress progress);
        void ClearSAPProgress(string pltID);
    }
}
