using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public DataTableAdapter FrzPrePacking_P(DataTableRequest dt)
        {
            return _DbContext.FrzPrePacking_P(dt);
        }

    }
}
