using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_I(FrzMaturationTunnelPalletReEntry obj);

        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_U(FrzMaturationTunnelPalletReEntry obj);

        FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_Entry(FrzMaturationTunnelPalletReEntry obj);

    }
}
