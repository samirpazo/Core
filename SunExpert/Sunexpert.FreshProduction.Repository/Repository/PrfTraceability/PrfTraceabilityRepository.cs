using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Traceability Europa - Paginated
        public DataTableAdapter PrfTraceabilityEur_P(DataTableRequest dt)
        {
            return _DbContext.PrfTraceabilityEur_P(dt);
        }
        #endregion

        #region Traceability Europa - Search
        public PrfTraceabilityEuropaCE PrfTraceabilityEur_S(PrfTraceabilityEuropaCE obj)
        {
            return _DbContext.PrfTraceabilityEur_S(obj);
        }
        #endregion
    }
}
