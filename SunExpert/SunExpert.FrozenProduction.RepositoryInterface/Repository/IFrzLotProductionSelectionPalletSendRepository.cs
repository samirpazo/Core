using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send(FrzLotProductionSelectionPalletSend obj);

        FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_U(FrzLotProductionSelectionPalletSend obj);

        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_S(FrzLotProductionSelectionPalletSend_SFilter obj);

        DataTableAdapter FrzLotProductionSelectionPalletSend_PrintQR(DataTableRequest dt);

        List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> FrzLotProductionSelectionPalletSendDetail_PrintQR(int LlpID);

        List<LotProductionSelectPalletDetails_PrintQRCE> FrzLotProductionSelectionPalletDetails_PrintQR(int LlpID);
        List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzLotProductionSelectionPalletSend_List(FrzLotProductionSelectionPalletSendFilter obj);

        FrzLotProductionSelectionPalletTransfer PrfLotProdSelectionPalletTransfer_I(FrzLotProductionSelectionPalletTransfer obj);


        FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_SearchByLlpID(int LlpID);


        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado
        List<FrzLotProdSelectionKGCE> FrzLotProdSelectionKG_L(FrzLotProdSelectionFilter obj);
        #endregion


        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado mermas
        List<FrzLotProdSelectionKGCE> FrzLotProdSelectionDecreaseKG_L(FrzLotProdSelectionFilter obj);
        #endregion

        #region Lot Production Supply - Pagination
        DataTableAdapter FrzLotProdSelection_P(DataTableRequest dt);
        #endregion



        #region Lista de pallets creados a partir de particiones o uniones
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPalletPartJoin();
        #endregion


        #region Seguimiento de donde vino el pallet
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_TrackingInformation(int LlpID);
        #endregion


        #region Buscar pallet donde esta el pallet en ambiente, tunel, camara o californiano
        FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_FindLocation(int LlpID);
        #endregion

        #region Cancelar ingresos a camaras
        void FrzLotProductionSelectionPalletSend_CancelMaturation(FrzLotProductionSelectionPalletSendFilter obj);
        #endregion
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getweighttypeselection(FrzLotProductionSelectionPalletSend_SFilter obj);
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getstateproccess(FrzLotProductionSelectionPalletSend_SFilter obj);
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightSiseFruit(FrzLotProductionSelectionPalletSend_SFilter obj);
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightVariaty(FrzLotProductionSelectionPalletSend_SFilter obj);

    }
}
