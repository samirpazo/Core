using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_L(FrzChamberDispatchTunnels obj)
        {
            return _DbContext.FrzChamberDispatchTunnels_L(obj);
        }

        public DataTableAdapter FrzChamberDispatchTunnels_P(DataTableRequest dtr)
        {
            return _DbContext.FrzChamberDispatchTunnels_P(dtr);
        }

        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsDetail_L(FrzChamberDispatchTunnelsCE obj)
        {
            return _DbContext.FrzChamberDispatchTunnelsDetail_L(obj);
        }

        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsMoved_I(FrzChamberDispatchTunnelsCE obj)
        {
            return _DbContext.FrzChamberDispatchTunnelsMoved_I(obj);
        }
        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_PalletExternal(FrzChamberDispatchTunnelsCE obj)
        {
            return _DbContext.FrzChamberDispatchTunnels_PalletExternal(obj);
        }



    }
}
