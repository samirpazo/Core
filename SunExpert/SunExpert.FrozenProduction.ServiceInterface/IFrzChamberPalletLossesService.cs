using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzChamberDispatchTunnelsCE FrzChamberPalletLosses_L(FrzChamberPalletLossesCE obj);
        int FrzChamberPalletLosses_I(List<FrzChamberIncomePalletDetailCE> obj);
        /*List<FrzChamberPalletLossesCE> FrzPackingArmedPalletDetail_L(FrzChamberPalletLossesCE obj);*/
        DataTableAdapter FrzChamberPalletLosses_P(DataTableRequest dt);
        List<FrzChamberPalletLossesCE> FrzIncomePalletAreaChamber_L(FrzChamberPalletLossesCE obj);
    }
}
