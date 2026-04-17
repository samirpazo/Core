using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfCreatePallet_P(DataTableRequest dtr)
        {
            return _DbContext.PrfCreatePallet_P(dtr);
        }
    }
}
