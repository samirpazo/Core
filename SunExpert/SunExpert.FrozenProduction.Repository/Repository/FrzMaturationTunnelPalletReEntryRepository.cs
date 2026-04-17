using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_I(FrzMaturationTunnelPalletReEntry obj)
        {
            return _DbContext.FrzMaturationTunnelPalletReEntry_I(obj);
        }

        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_U(FrzMaturationTunnelPalletReEntry obj)
        {
            return _DbContext.FrzMaturationTunnelPalletReEntry_U(obj);
        }

        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPalletReEntry_Entry(FrzMaturationTunnelPalletReEntry obj)
        {
            return _DbContext.FrzMaturationTunnelPalletReEntry_Entry(obj);
        }


    }
}
