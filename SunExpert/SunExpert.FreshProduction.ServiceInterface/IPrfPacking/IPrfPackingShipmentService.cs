using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Packing Shipment - Paginated
        DataTableAdapter PrfPackingShipment_P(DataTableRequest dt);
        #endregion

        #region Packing Shipment - Save
        PrfPalletPrePacking PrfPackingShipment_Save(PrfPalletPrePacking obj);
        #endregion

        #region Packing - GeneratedPrePacking
        List<PrfPackingPreGeneratedCE> PrfPackingPreGenerated_R(int PckID);
        #endregion
        void PrfPacking_UOrdID(int PckID, int requestID);

        #region Packing - GeneratedPrePacking Senasa
        List<PrfSenasa41CE> PrfPackingPreSenasaGenerated_R(PrfPackingPreSenasaGeneratedCE obj);
        #endregion

        #region Packing List

        #region Packing List - Paginated
        DataTableAdapter PrfPackingList_P(DataTableRequest dt);
        #endregion

        #region Packing List - Modificar el Estado de Documentacion
        void PrfPackingList_U_DocStatus(PrfPalletPrePackingCE dt);
        #endregion

        #region Packing List - Update Position Pallet
        PrfPalletPrePackingDetail PrfPackingListPosition_U(PrfPalletPrePackingDetail obj);

        PrfPalletPrePackingDetail PrfPackingListPositionMassive_U(List<PrfPalletPrePackingDetail> obj);
        #endregion

        #endregion


        #region Packing - trazabilidad pallet
        PrfTraceabilityEuropaCE PrfPackingTraceability_S(int PltID);
        #endregion

        #region update prepackingdetail
        int PrfPalletPrePackingDetail_U(PrfPalletPrePackingDetailCE obj);
        #endregion

        #region Packing - GeneratedPrePacking
        List<PrfPackingShipmentCE> getPrePackingList(PrfPackingShipmentCE filter);
        #endregion
    }
}
