using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public DataTableAdapter FrzMaturationState_P(DataTableRequest dt)
        {
            return _DbContext.FrzMaturationState_P(dt);
        }

    }
}
