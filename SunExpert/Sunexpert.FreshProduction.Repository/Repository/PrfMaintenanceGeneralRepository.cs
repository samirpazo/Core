using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository

    {
        public DataTableAdapter PrfMaintenanceGeneral_P(DataTableRequest dt)
        {
            return _DbContext.PrfMaintenanceGeneral_P(dt);
        }
    }
}
