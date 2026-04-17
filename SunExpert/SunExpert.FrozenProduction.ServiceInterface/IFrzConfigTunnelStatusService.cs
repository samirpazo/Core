using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzConfigTunnelStatus FrzConfigTunnelStatus_Save(FrzConfigTunnelStatus obj);

        DataTableAdapter FrzConfigTunnelStatus_P(DataTableRequest dr);

        //List<FrzConfigTunnelStatusCE> FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj);
    }
}
