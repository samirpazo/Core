using System.Collections.Generic;
using Org.BouncyCastle.Asn1.Ocsp;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Packing Shipment - Paginated
        public DataTableAdapter PrfPackingShipment_P(DataTableRequest dt)
        {
            return _DbContext.PrfPackingShipment_P(dt);
        }
        #endregion




        #region Packing - Generated Pre-Packing Senasa
        public List<PrfSenasa41CE> PrfPackingPreSenasaGenerated_R(PrfPackingPreSenasaGeneratedCE obj)
        {
            return _DbContext.PrfPackingPreSenasaGenerated_R(obj);
        }
        #endregion

        #region Packing List
        #region Packing List - Paginated
        public DataTableAdapter PrfPackingList_P(DataTableRequest dt)
        {
            return _DbContext.PrfPackingList_P(dt);
        }
        #endregion
        #region Packing List - Modificar el Estado de Documentacion
        public void PrfPackingList_U_DocStatus(PrfPalletPrePackingCE obj)
        {
            _DbContext.PrfPackingList_U_DocStatus(obj);
        }
        #endregion
        #region Packing - Generated Pre-Packing
        public List<PrfPackingPreGeneratedCE> PrfPackingPreGenerated_R(int PckID)
        {
            return _DbContext.PrfPackingPreGenerated_R(PckID);
        }
        #endregion
        #endregion

        public void PrfPacking_UOrdID(int PckID, int requestID)
        {
            _DbContext.PrfPacking_UOrdID(PckID, requestID);
        }

        public void PrfPackingListPositionMassive_U(List<PrfPalletPrePackingDetail> obj)
        {
            _DbContext.PrfPackingListPositionMassive_U(obj);
        }

        #region Packing - trazabilidad pallet
        public PrfTraceabilityEuropaCE PrfPackingTraceability_S(int PltID)
        {
            return _DbContext.PrfPackingTraceability_S(PltID);
        }
        #endregion

        #region update prepackingdetail
        public int PrfPalletPrePackingDetail_U(PrfPalletPrePackingDetailCE obj)
        {
            return _DbContext.PrfPalletPrePackingDetail_U(obj);
        }
        #endregion

        #region Packing - getPrePackingList
        public List<PrfPackingShipmentCE> getPrePackingList(PrfPackingShipmentCE filter)
        {
            return _DbContext.getPrePackingList(filter);
        }
        #endregion
    }
}
