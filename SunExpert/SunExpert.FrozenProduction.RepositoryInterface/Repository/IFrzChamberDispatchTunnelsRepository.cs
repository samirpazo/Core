using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzChamberDispatchTunnels_P(DataTableRequest dtr);
        List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_L(FrzChamberDispatchTunnels obj);
        FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsDetail_L(FrzChamberDispatchTunnelsCE obj);
        FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsMoved_I(FrzChamberDispatchTunnelsCE obj);
        List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_PalletExternal(FrzChamberDispatchTunnelsCE obj);
    }
}
