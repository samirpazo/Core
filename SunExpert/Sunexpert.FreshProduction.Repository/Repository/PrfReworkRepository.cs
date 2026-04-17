using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfLotDiscartRework_P(DataTableRequest dt)
        {
            return _DbContext.PrfLotDiscartRework_P(dt);
        }
    }
}
