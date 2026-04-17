using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Reception Fresh - Paginated
        DataTableAdapter ListTreatment_P(DataTableRequest dt);
        #endregion      

        List<TreatmentCE> ListTreatment_U(PrfTreatmentFilter obj);
    }
}
