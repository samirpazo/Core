using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {


        #region Lot Production Calibrated - Pagination
        DataTableAdapter PrfLotProdCalibrated_P(DataTableRequest dt);
        #endregion

        #region Lot Production Calibrated - Search Pallet
        List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPallet_S(PrfLotProdSupplyPalletCE obj);
        #endregion

        #region Lot Production Calibrated - Listar todos los pallet enviados
        List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSend_S(PrfLotProdCalibratedFilter obj);
        #endregion

        #region Lot Production Calibrated - Listar todos los pallet enviados fsma
        List<PrfLotProdSupplyPalletSendCE> PrfLotProdSupplyPalletSendM_S(PrfLotProdCalibratedFilter obj);
        #endregion

        #region Lot Production Calibrated - Definicion Pallet
        List<PrfLotProdSupplyPalletCE> PrfLotProdSupplyPalletDed_S(int PrsID, byte TypeCrop);
        #endregion

        #region Lot Production Calibrated - Grabar Armar Pallet
        PrfLotProdSupplyPallet PrfLotProdSupplyPallet_Save(PrfLotProdSupplyPallet obj);
        #endregion

        #region Lot Production Calibrated - enviar Pallet
        PrfLotProdSupplyPalletSendCE PrfLotProdSupplyPallet_Send(PrfLotProdSupplyPalletArmedCE obj);
        #endregion

        #region Lot Production Calibrated - transferir Pallet
        PrfLotProdSupplyPalletTransfer PrfLotProdSupplyPalletTransfer_I(PrfLotProdSupplyPalletTransfer obj);
        #endregion

        #region Lot Production Calibrated - Paginated para Imprimir QR
        DataTableAdapter PrfLotProdCalibratedPrintQR_P(DataTableRequest dt);
        #endregion

        #region Lot Production Calibrated - Buscar Detalle de Parihuela para imprimir QR
        List<PrfLotProdSupplyPrintDetailQRCE> PrfLotProdCalibratedDetailPrintQR_S(int LlpID);
        #endregion

        #region Lot Production Calibrated Supply - Iniciar Calibrado
        PrfLotProdCalibratedSupply PrfLotProdCalibratedSupply_Save(PrfLotProdCalibratedSupply obj);
        #endregion

        #region Lot Production Calibrated Supply - Listar parihuelas abastecidas segun Lot Produccion
        List<PrfLotProdCalibratedSupplyPalletCE> PrfLotProdCalibratedSupply_S(byte TypeShip, int? RcfID, int? TrnID);
        #endregion

        #region Lot Production Calibrated Supply - Pagination
        DataTableAdapter PrfLotProdCalibratedSupply_P(DataTableRequest dt);
        #endregion

        #region Lot Production Calibrated - Cerrar Lote Calibrado
        PrfLotProdSupplyPallet PrfLotProdCalibrated_Close(PrfLotProdSupplyPallet obj);
        #endregion

        #region Lot Production Calibrated -Anular Parihuela
        PrfLotProdCalibratedSupply PrfLotProdCalibrated_AnulatePal(PrfLotProdCalibratedSupply obj);
        #endregion



        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Calibrado
        List<PrfLotProdCalibratedKGCE> PrfLotProdCalibratedKG_L(PrfLotProdCalibratedFilter obj);
        #endregion

        #region Lot Production Calibrated - List Cantidad de Kilos por Lote Empaque
        List<PrfLotProdPackingKGCE> PrfLotProdPackingKG_L(PrfLotProdCalibratedFilter obj);
        #endregion

        #region Lot Production Calibrated - listar lotes de producción x certificacion pendientes 
        DataTableAdapter PrfLotProdEarningCertification_P(DataTableRequest dt);
        #endregion

        #region Lot Production Calibrated - reportes all
        PrfLotProdCalibratedReportCE PrfLotProdCalibratedReportAll(PrfLotProdCalibratedReportCE obj);
        DataTable PrfCalibrateReportPdf(PrfReportCalibratePDF obj);
        #endregion

        //#region Lot Production Calibrated - Buscar Lote Produccion por QR
        //List<PrfLotProdCalibratedSupplyCE> PrfLotProdCalibratedSupplyQR_S(PrfLotProdCalibratedFilter obj);
        //#endregion

        #region Obtener lotes para transferencia de Kilos
        List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_Transfer();
        #endregion


        #region Obtener lotes para transferencia de Kilos viniendo de walmart
        List<PrfLotProdSupplyPalletSendTransferCE> PrfLotProdSupplyPalletSend_TransferWalmart();
        #endregion
    }
}
