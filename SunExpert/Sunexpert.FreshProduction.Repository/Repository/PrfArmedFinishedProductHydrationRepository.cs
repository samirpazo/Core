using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        public DataTableAdapter PrfArmedFinishedProductHydration_P(DataTableRequest dt)
        {
            return _DbContext.PrfArmedFinishedProductHydration_P(dt);
        }
    }
}
