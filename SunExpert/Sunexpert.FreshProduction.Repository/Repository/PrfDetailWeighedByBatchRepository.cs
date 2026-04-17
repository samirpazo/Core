using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfDetailWeighedByBatch_P(DataTableRequest dt)
        {
            return _DbContext.PrfDetailWeighedByBatch_P(dt);
        }
    }
}
