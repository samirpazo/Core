using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzChamberDispatchTunnels_P(DataTableRequest dtr);
        FrzChamberDispatchTunnels FrzChamberDispatchTunnels_Save(FrzChamberDispatchTunnels obj);
        List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_L(FrzChamberDispatchTunnels obj);
        FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsDetail_L(FrzChamberDispatchTunnelsCE obj);
        FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsMoved_I(FrzChamberDispatchTunnelsCE obj);
        List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_PalletExternal(FrzChamberDispatchTunnelsCE obj);

    }
}
