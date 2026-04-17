using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Traceability Europa - Paginated
        DataTableAdapter PrfTraceabilityEur_P(DataTableRequest dt);
        #endregion

        #region Traceability Europa - Search
        PrfTraceabilityEuropaCE PrfTraceabilityEur_S(PrfTraceabilityEuropaCE obj);
        #endregion
    }
}
