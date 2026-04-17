using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_I(FrzMaturationTunnelPalletReEntry obj);

        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_U(FrzMaturationTunnelPalletReEntry obj);

        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_Entry(FrzMaturationTunnelPalletReEntry obj);

    }
}
