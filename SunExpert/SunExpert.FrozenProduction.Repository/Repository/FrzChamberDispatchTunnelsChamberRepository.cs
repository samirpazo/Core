using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzChamberDispatchTunnelsChamberCE> FrzChamberDispatchTunnelsChamber_List(FrzChamberDispatchTunnelsChamber obj)
        {
            return _DbContext.FrzChamberDispatchTunnelsChamber_List(obj);
        }


    }
}
