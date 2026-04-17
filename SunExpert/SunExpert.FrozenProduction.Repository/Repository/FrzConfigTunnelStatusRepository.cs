using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzConfigTunnelStatus_P(DataTableRequest dt)
        {
            return _DbContext.FrzConfigTunnelStatus_P(dt);
        }

        //public List<FrzConfigTunnelStatusCE> FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj)
        //{
        //    return _DbContext.FrzConfigTunnelStatus_L(obj);
        //}
    }
}
