using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzPackingAssingBingToTable_P(DataTableRequest dt)
        {
            return _DbContext.FrzPackingAssingBingToTable_P(dt);
        }
    }
}
