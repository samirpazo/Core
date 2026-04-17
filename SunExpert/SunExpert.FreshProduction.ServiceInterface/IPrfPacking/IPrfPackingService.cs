using System.Collections.Generic;
using System.Threading.Tasks;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Packing - Cargar Clientes
        List<PrfPackingCustomerCE___> PrfPackingCustomer_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Cargar Orden de Produccion
        List<PrfPackingOrderProductionCE___> PrfPackingOrderProduction_S(PrfPackingFilter obj);
        #endregion

        //***********************************************************************************************
        #region Packing - Cargar Lote de Produccion
        List<PrfPackingLotProductionCE> PrfPackingLotProduction_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Cargar Orden Pedido
        List<PrfPackingOrderCE> PrfPackingOrder_S(PrfPackingFilter obj);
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

        #region Packing - Paginated
        DataTableAdapter PrfPacking_P(DataTableRequest dt);
        #endregion

        #region Packing - Save
        PrfPacking PrfPacking_Save(PrfPacking obj);
        #endregion

        #region Packing - Ocultar Parihuela
        void PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int UsrUpdateID);
        #endregion

        #region Packing - Load Orden de Fabricacion
        PrfPackingOrderFabricationCE LoadOrderFabrication(int UwoOrderProductionID, SecUserSAPCE userSAP);
        Task<PrfPackingOrderFabricationCE> LoadOrderFabricationDemo(int UwoOrderProductionID, SecUserSAPCE userSAP);
        #endregion

        #region - Grabar SAP
        bool PrfPackingSAP_Save(PrfPackingSAP obj, SecUserSAPCE userSAP);
        Task<bool> PrfPackingSAP_SaveDemo(PrfPackingSAP obj, SecUserSAPCE userSAP);
        #endregion

        #region Packing - Actualizar estado subida a sap
        void PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction);
        #endregion

        #region RE-Packing - Search
        List<PrfPackingCE> PrfREPackingSearch_S(PrfPackingFilter obj);
        #endregion

        #region Packing - Listar
        List<PrfPackingCE> PrfPacking_L(byte TypeDestinity);
        #endregion

        List<PrfPackingCE> PrfPackingValidateSAP(int pltID);
        List<PrfPackingDetailCE> SearchLotsUsed(PrfPackingCE obj);
        PrfPackingCE PrfPacking_syncSap(PrfPackingCE obj);

        #region Actualizar OrdID en PrfPallet
        void PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD);
        #endregion
    }
}
