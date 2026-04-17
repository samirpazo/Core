using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {

        #region Listar pallets listos para pasar a desinfección
        List<FrzPalletProcessCE> FrzPalletProcess_L(FrzPalletProcessFilterCE filter);
        #endregion

        DataTableAdapter FrzPalletProcess_P(DataTableRequest dt);

        List<FrzLotProductionSelectionPalletSendCE> FrzPalletProcess_PrintQR(FrzPalletProcessCE obj);


        #region Obtener información del pallet procesado por ID
        FrzPalletProcessCE FrzPalletProcess_Search(FrzPalletProcessCE obj);
        #endregion


    }
}
