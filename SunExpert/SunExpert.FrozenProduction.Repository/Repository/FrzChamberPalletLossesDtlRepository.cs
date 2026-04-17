using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzChamberPalletLossesDtl_P(DataTableRequest dt)
        {
            return _DbContext.FrzChamberPalletLossesDtl_P(dt);
        }
    }
}
