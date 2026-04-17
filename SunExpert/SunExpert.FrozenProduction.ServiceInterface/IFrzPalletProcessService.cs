using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {

        #region Agregar un pallet a proceso
        FrzPalletProcess FrzPalletProcess_Save(FrzPalletProcess obj);
        #endregion


        #region Listar pallets listos para pasar a desinfección
        List<FrzPalletProcessCE> FrzPalletProcess_L(FrzPalletProcessFilterCE filter);
        #endregion

        DataTableAdapter FrzPalletProcess_P(DataTableRequest dr);


        List<FrzLotProductionSelectionPalletSendCE> FrzPalletProcess_PrintQR(FrzPalletProcessCE obj);

        #region Obtener información del pallet procesado por ID
        FrzPalletProcessCE FrzPalletProcess_Search(FrzPalletProcessCE obj);
        #endregion

    }
}
