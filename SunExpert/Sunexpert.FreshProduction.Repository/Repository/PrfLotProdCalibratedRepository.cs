using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Paginated
        public DataTableAdapter PrfLotProdCalibrated_P(DataTableRequest dt)
        {
            return _DbContext.PrfLotProdCalibrated_P(dt);
        }
        #endregion

        #region Search Pallet
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPallet_S(PrfLotProdSupplyPalletCE obj)
        {
            return _DbContext.PrfLotProdSupplyPallet_S(obj);
        }
        #endregion

        #region Listar todos los Pallet enviados
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSend_S(PrfLotProdCalibratedFilter obj)
        {
            return _DbContext.PrfLotProdSupplyPalletSend_S(obj);
        }
        #endregion

        #region Listar todos los Pallet enviados fsma
        public List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSendM_S(PrfLotProdCalibratedFilter obj)
        {
            return _DbContext.PrfLotProdSupplyPalletSendM_S(obj);
        }
        #endregion

        #region Search Pallet Definicion
        public List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPalletDed_S(int PrsID, byte TypeCrop)
        {
            return _DbContext.PrfLotProdSupplyPalletDed_S(PrsID, TypeCrop);
        }
        #endregion

        #region Lot Production Calibrated - Paginated para Imprimir QR
        public DataTableAdapter PrfLotProdCalibratedPrintQR_P(DataTableRequest dt)
        {
            return _DbContext.PrfLotProdCalibratedPrintQR_P(dt);
        }
        #endregion

        #region Buscar Detalle de Parihuela para imprimir QR
        public List<PrfLotProdSupplyPrintDetailQRCE> PrfLotProdCalibratedDetailPrintQR_S(int LlpID)
        {
            return _DbContext.PrfLotProdCalibratedDetailPrintQR_S(LlpID);
        }
        #endregion

        #region send
        public PrfLotProdSupplyPalletSendCE PrfLotProdSupplyPallet_Send(PrfLotProdSupplyPalletArmedCE obj)
        {
            return _DbContext.PrfLotProdSupplyPallet_Send(obj);
        }
        #endregion

        #region transferir pallet
        public PrfLotProdSupplyPalletTransfer PrfLotProdSupplyPalletTransfer_I(PrfLotProdSupplyPalletTransfer obj)
        {
            return _DbContext.PrfLotProdSupplyPalletTransfer_I(obj);
        }
        #endregion

        #region Lot Production Calibrated Supply - Pagination
        public DataTableAdapter PrfLotProdCalibratedSupply_P(DataTableRequest dt)
        {
            return _DbContext.PrfLotProdCalibratedSupply_P(dt);
        }
        #endregion

        #region Lot Production Calibrated Supply - Listar parihuelas abastecidas segun Lot Produccion
        public List<PrfLotProdCalibratedSupplyPalletCE> PrfLotProdCalibratedSupply_S(byte TypeShip, int? RcfID, int? TrnID)
        {
            return _DbContext.PrfLotProdCalibratedSupply_S(TypeShip, RcfID, TrnID);
        }
        #endregion

        #region Cerrar Lote Calibrado
        public PrfLotProdSupplyPallet PrfLotProdCalibrated_Close(PrfLotProdSupplyPallet obj)
        {
            return _DbContext.PrfLotProdCalibrated_Close(obj);
        }
        #endregion

        #region Anular Parihuela
        public PrfLotProdCalibratedSupply PrfLotProdCalibrated_AnulatePal(PrfLotProdCalibratedSupply obj)
        {
            return _DbContext.PrfLotProdCalibrated_AnulatePal(obj);
        }
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        public List<PrfLotProdCalibratedKGCE> PrfLotProdCalibratedKG_L(PrfLotProdCalibratedFilter obj)
        {
            return _DbContext.PrfLotProdCalibratedKG_L(obj);
        }
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Empaque
        public List<PrfLotProdPackingKGCE> PrfLotProdPackingKG_L(PrfLotProdCalibratedFilter obj)
        {
            return _DbContext.PrfLotProdPackingKG_L(obj);
        }
        #endregion

        #region Lot Production Calibrated - listar lotes de producción x certificacion pendientes 
        public DataTableAdapter PrfLotProdEarningCertification_P(DataTableRequest dt)
        {
            return _DbContext.PrfLotProdEarningCertification_P(dt);
        }
        #endregion

        #region Lot Production Calibrated -reportes all
        public PrfLotProdCalibratedReportCE PrfLotProdCalibratedReportAll(PrfLotProdCalibratedReportCE obj)
        {
            return _DbContext.PrfLotProdCalibratedReportAll(obj);
        }

        public DataTable PrfCalibrateReportPdf(PrfReportCalibratePDF obj)
        {
            return _DbContext.PrfCalibrateReportPdf(obj);
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_Transfer()
        {
            return _DbContext.PrfLotProdSupplyPalletSend_Transfer();
        }
        #endregion


        #region Obtener lotes para transferencia de Kilos viniendo de walmart
        public List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_TransferWalmart()
        {
            return _DbContext.PrfLotProdSupplyPalletSend_TransferWalmart();
        }
        #endregion
    }
}
