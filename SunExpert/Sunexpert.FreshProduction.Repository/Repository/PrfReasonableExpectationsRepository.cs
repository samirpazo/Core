using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfReasonableExpectations_P(DataTableRequest dtr)
        {
            return _DbContext.PrfReasonableExpectations_P(dtr);
        }

    }
}
