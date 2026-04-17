using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzConfigurationFrozen_P(DataTableRequest dt)
        {
            return _DbContext.FrzConfigurationFrozen_P(dt);
        }
    }
}
