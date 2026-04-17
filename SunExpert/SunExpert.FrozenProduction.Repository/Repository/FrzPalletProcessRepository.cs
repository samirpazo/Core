using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        #region Listar pallets listos para pasar a desinfección
        public List<FrzPalletProcessCE> FrzPalletProcess_L(FrzPalletProcessFilterCE filter)
        {
            return _DbContext.FrzPalletProcess_L(filter);
        }
        #endregion


        public DataTableAdapter FrzPalletProcess_P(DataTableRequest dt)
        {
            return _DbContext.FrzPalletProcess_P(dt);
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzPalletProcess_PrintQR(FrzPalletProcessCE obj)
        {
            return _DbContext.FrzPalletProcess_PrintQR(obj);
        }


        #region Obtener información del pallet procesado por ID
        public FrzPalletProcessCE FrzPalletProcess_Search(FrzPalletProcessCE obj)
        {
            return _DbContext.FrzPalletProcess_Search(obj);
        }
        #endregion

    }
}
