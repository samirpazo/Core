using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Repository
{
    using Sunexpert.FreshProduction.Domain.Filter;
    using SunExpert.Helper.Plugin;
    public partial class FreshProductionRepository
    {
        #region Paginated
        public DataTableAdapter ListTreatment_P(DataTableRequest dt)
        {
            return _DbContext.ListTreatment_P(dt);
        }
        #endregion
        #region save treatment
        public List<Domain.Customize.TreatmentCE> ListTreatment_U(PrfTreatmentFilter obj)
        {
            return _DbContext.ListTreatment_U(obj);
        }
        #endregion
    }
}
