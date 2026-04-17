using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Treatment - Paginated
        DataTableAdapter ListTreatment_P(DataTableRequest dt);
        #endregion
        #region save treatment
        List<TreatmentCE> ListTreatment_U(PrfTreatmentFilter obj);
        #endregion
    }
}
