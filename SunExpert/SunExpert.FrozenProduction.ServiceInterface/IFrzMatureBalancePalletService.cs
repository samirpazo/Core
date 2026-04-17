using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Agregar una particion de un pallet dentro del tunnel
        FrzMatureBalancePallet FrzMatureBalancePallet_Save(FrzMatureBalancePallet obj);
        #endregion


        #region Listar pallets que han sido particionados y pueden ser unidos
        List<FrzLotProductionSelectionPalletSendCE> FrzLotProductionSelectionPalletSend_ListPartition(int LlpID);
        #endregion


        #region Unir pallets en un solo
        void FrzMatureBalancePallet_JoinPalletsTunnel(FrzMatureBalancePalletFilter obj);
        #endregion


    }
}
