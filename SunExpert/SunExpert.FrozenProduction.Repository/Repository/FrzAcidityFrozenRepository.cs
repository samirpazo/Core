using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzAcidityFrozen_P(DataTableRequest dt)
        {
            return _DbContext.FrzAcidityFrozen_P(dt);
        }
    }
}
