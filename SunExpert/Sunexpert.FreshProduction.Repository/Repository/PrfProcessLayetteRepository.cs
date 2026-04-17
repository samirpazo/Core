using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public DataTableAdapter ProcessLayette_P(DataTableRequest dtr)
        {
            return _DbContext.ProcessLayette_P(dtr);
        }
    }
}
