using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    //IFrzConfigTunnelStatusRepository
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzConfigTunnelStatus_P(DataTableRequest dt);

        //List<FrzConfigTunnelStatusCE> FrzConfigTunnelStatus_L(FrzConfigTunnelStatusCE obj);
    }

}
