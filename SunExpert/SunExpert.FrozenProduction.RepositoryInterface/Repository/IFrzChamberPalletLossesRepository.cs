using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzChamberDispatchTunnelsCE FrzChamberPalletLosses_L(FrzChamberPalletLossesCE obj);
        int FrzChamberPalletLosses_I(FrzChamberIncomePalletDetailCE obj);
        DataTableAdapter FrzChamberPalletLosses_P(DataTableRequest dt);
        List<FrzChamberPalletLossesCE> FrzIncomePalletAreaChamber_L(FrzChamberPalletLossesCE obj);
    }
}
