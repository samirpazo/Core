using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCategoryStateFruit_P(DataTableRequest dt)
        {
            return _DbContext.FrzCategoryStateFruit_P(dt);
        }
    }
}
