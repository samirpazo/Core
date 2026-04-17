using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzCalifornian_P(DataTableRequest obj)
        {
            return _DbContext.FrzCalifornian_P(obj);
        }
    }
}
