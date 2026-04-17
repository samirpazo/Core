using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_Send(FrzLotProductionSelectionPalletSend obj)
        {
            return _DbContext.FrzLotProductionSelectionPallet_Send(obj);
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_S(
            FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_S(obj);
        }

        public FrzLotProductionSelectionPalletSend FrzLotProductionSelectionPallet_U(FrzLotProductionSelectionPalletSend obj)
        {
            return _DbContext.FrzLotProductionSelectionPallet_U(obj);
        }


        public DataTableAdapter FrzLotProductionSelectionPalletSend_PrintQR(DataTableRequest dt)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_PrintQR(dt);
        }

        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzLotProductionSelectionPalletSend_List(FrzLotProductionSelectionPalletSendFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_list(obj);
        }

        public List<FrzLotProductionSelectionPalletSendDetailPrintQRCE> FrzLotProductionSelectionPalletSendDetail_PrintQR(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletSendDetail_PrintQR(LlpID);
        }

        public List<LotProductionSelectPalletDetails_PrintQRCE> FrzLotProductionSelectionPalletDetails_PrintQR(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletDetails_PrintQR(LlpID);
        }

        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_SearchByLlpID(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_SearchByLlpID(LlpID);
        }

        #region transferir pallet
        public FrzLotProductionSelectionPalletTransfer PrfLotProdSelectionPalletTransfer_I(FrzLotProductionSelectionPalletTransfer obj)
        {
            return _DbContext.PrfLotProdSelectionPalletTransfer_I(obj);
        }
        #endregion

        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionKG_L(FrzLotProdSelectionFilter obj)
        {
            return _DbContext.FrzLotProdSelectionKG_L(obj);
        }
        #endregion

        #region Lot Production selection - List Cantidad de Kilos por Lote Calibrado mermas
        public List<FrzLotProdSelectionKGCE> FrzLotProdSelectionDecreaseKG_L(FrzLotProdSelectionFilter obj)
        {
            return _DbContext.FrzLotProdSelectionDecreaseKG_L(obj);
        }
        #endregion

        #region Lot Production Supply - Pagination
        public DataTableAdapter FrzLotProdSelection_P(DataTableRequest dt)
        {
            return _DbContext.FrzLotProdSelection_P(dt);
        }
        #endregion



        #region Lista de pallets creados a partir de particiones o uniones
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPalletPartJoin()
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_ListPalletPartJoin();
        }
        #endregion


        #region Seguimiento de donde vino el pallet
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_TrackingInformation(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_TrackingInformation(LlpID);
        }
        #endregion


        #region Buscar pallet donde esta el pallet en ambiente, tunel, camara o californiano
        public FrzLotProductionSelectionPalletSendCE FrzLotProductionSelectionPalletSend_FindLocation(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_FindLocation(LlpID);
        }
        #endregion


        #region Cancelar ingresos a camaras
        public void FrzLotProductionSelectionPalletSend_CancelMaturation(FrzLotProductionSelectionPalletSendFilter obj)
        {
            _DbContext.FrzLotProductionSelectionPalletSend_CancelMaturation(obj);
        }
        #endregion
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getweighttypeselection(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_Getweighttypeselection(obj);
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_Getstateproccess(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_Getstateproccess(obj);
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightSiseFruit(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_GetweightSiseFruit(obj);
        }
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_GetweightVariaty(FrzLotProductionSelectionPalletSend_SFilter obj)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_GetweightVariaty(obj);
        }
    }
}
