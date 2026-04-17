using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Packing - Cargar Clientes
        public List<PrfPackingCustomerCE___> PrfPackingCustomer_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingCustomer_S(obj);
        }
        #endregion

        #region Packing - Cargar Orden de Produccion
        public List<PrfPackingOrderProductionCE___> PrfPackingOrderProduction_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingOrderProduction_S(obj);
        }
        #endregion

        //************************** ||**||**||*****************************************
        #region Packing - Cargar Lote de Produccion
        public List<PrfPackingLotProductionCE> PrfPackingLotProduction_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingLotProduction_S(obj);
        }
        #endregion

        #region Packing - Cargar Nro Pedido
        public List<PrfPackingOrderCE> PrfPackingOrder_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingOrder_S(obj);
        }
        #endregion

        #region Packing - Paginated
        public DataTableAdapter PrfPacking_P(DataTableRequest dt)
        {
            return _DbContext.PrfPacking_P(dt);
        }
        #endregion

        #region Packing - Search
        public List<PrfPackingSearchCE> PrfPackingSearch_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingSearch_S(obj);
        }
        #endregion

        #region Packing - Search Parihuela
        public List<PrfPackingStretcherCE> PrfPackingStretcher_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingStretcher_S(obj);
        }
        #endregion

        #region Packing - Detail
        public List<PrfPackingDetailCE> PrfPackingDetail_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfPackingDetail_S(obj);
        }
        #endregion

        #region Packing - Actualizar estado subida a sap
        public void PrfPackingUpdateStateSAP(int PltID, string KeyOrderProduction)
        {
            _DbContext.PrfPackingUpdateStateSAP(PltID, KeyOrderProduction);
        }
        #endregion

        #region Packing - Ocultar Parihuela
        public void PrfPackingParihuela_Hide(PrfPackingParihuelaHideCE obj, int UsrUpdateID)
        {
            _DbContext.PrfPackingParihuela_Hide(obj, UsrUpdateID);
        }
        #endregion

        #region RE-Packing - Search
        public List<PrfPackingCE> PrfREPackingSearch_S(PrfPackingFilter obj)
        {
            return _DbContext.PrfREPackingSearch_S(obj);
        }
        #endregion

        public void PrfPacking_ShipmentDetail_U(int PltID, int UsrCreateID)
        {
             _DbContext.PrfPacking_ShipmentDetail_U(PltID, UsrCreateID);
        }

        public void PrfSapServiceLayer(PrfSAPServiceLayer objSAP)
        {
            _DbContext.PrfSapServiceLayer(objSAP);
        }

        public List<PrfPackingCE> PrfPacking_L(byte TypeDestinity)
        {
            return _DbContext.PrfPacking_L(TypeDestinity);
        }

        public List<PrfPackingCE> PrfPackingValidateSAP(int pltID)
        {
            return _DbContext.PrfPackingValidateSAP(pltID);
        }

        public List<PrfPackingDetailCE> SearchLotsUsed(PrfPackingCE obj)
        {
            return _DbContext.SearchLotsUsed(obj);
        }

        #region Actualizar OrdID en PrfPallet
        public void PrfPacking_UpdateOrd(string OrdID, string OrdIDOLD)
        {
            _DbContext.PrfPacking_UpdateOrd(OrdID, OrdIDOLD);
        }
        #endregion

        public PrfPackingCE PrfPacking_syncSap(PrfPackingCE obj)
        {
            return _DbContext.PrfPacking_syncSap(obj);
        }

        public PrfPackingSAP PrfPackingValidationSAP(PrfPackingSAP obj)
        {
            return _DbContext.PrfPackingValidationSAP(obj);
        }

        public int GetDocEntryInventoryGenExit(int baseEntry)
        {
            return _DbContext.GetDocEntryInventoryGenExit(baseEntry);
        }

        public int GetDocEntryInventoryGenEntry(int baseEntry)
        {
            return _DbContext.GetDocEntryInventoryGenEntry(baseEntry);
        }

        #region SAP Progress Tracking
        public PrfPackingSAPProgress GetSAPProgressWithLock(string pltID)
        {
            return _DbContext.GetSAPProgressWithLock(pltID);
        }

        public void SaveSAPProgress(PrfPackingSAPProgress progress)
        {
            _DbContext.SaveSAPProgress(progress);
        }

        public void ClearSAPProgress(string pltID)
        {
            _DbContext.ClearSAPProgress(pltID);
        }
        #endregion
    }
}
