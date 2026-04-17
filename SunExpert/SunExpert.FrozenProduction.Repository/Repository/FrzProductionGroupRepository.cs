using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzProductionGroup_P(DataTableRequest dt)
        {
            return _DbContext.FrzProductionGroup_P(dt);
        }


    }
}
