using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Listar pallets que han sido particionados y pueden ser unidos
        public List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPartition(int LlpID)
        {
            return _DbContext.FrzLotProductionSelectionPalletSend_ListPartition(LlpID);
        }
        #endregion

        #region Unir pallets en un solo
        public void FrzMatureBalancePallet_JoinPalletsTunnel(FrzMatureBalancePalletFilter obj)
        {
            _DbContext.FrzMatureBalancePallet_JoinPalletsTunnel(obj);
        }
        #endregion
    }
}
