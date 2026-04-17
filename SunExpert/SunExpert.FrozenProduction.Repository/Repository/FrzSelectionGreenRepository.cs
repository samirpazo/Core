using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzSelectionGreen_P(DataTableRequest dr)
        {
            return _DbContext.FrzSelectionGreen_P(dr);
        }
    }
}
