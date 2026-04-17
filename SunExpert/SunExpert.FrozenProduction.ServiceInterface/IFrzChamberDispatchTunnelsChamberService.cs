using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzChamberDispatchTunnelsChamber FrzChamberDispatchTunnelsChamber_Save(FrzChamberDispatchTunnelsChamber obj);
        List<FrzChamberDispatchTunnelsChamberCE> FrzChamberDispatchTunnelsChamber_List(FrzChamberDispatchTunnelsChamber obj);


    }
}
