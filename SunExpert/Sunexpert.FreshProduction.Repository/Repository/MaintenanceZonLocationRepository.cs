using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter MaintenanceZonLocation_P(DataTableRequest dt)
        {
            return _DbContext.MaintenanceZonLocation_P(dt);
        }
    }
}
