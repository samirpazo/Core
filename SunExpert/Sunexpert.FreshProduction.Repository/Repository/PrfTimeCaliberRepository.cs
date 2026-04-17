using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter PrfTimeCaliber_P(DataTableRequest dtr)
        {
            return _DbContext.PrfTimeCaliber_P(dtr);
        }
    }
}
