using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        #region Traceability Europa - Paginated
        DataTableAdapter PrfTraceabilityEur_P(DataTableRequest dt);
        #endregion

        #region Traceability Europa - Search
        PrfTraceabilityEuropaCE PrfTraceabilityEur_S(PrfTraceabilityEuropaCE obj);
        #endregion
    }
}
