using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public DataTableAdapter FrzTreatment_P(DataTableRequest dt)
        {
            return _DbContext.FrzTreatment_P(dt);
        }
        public List<FrzTreatmentCE> FrzTreatment_L(FrzTreatmentCE obj)
        {
            return _DbContext.FrzTreatment_L(obj);
        }

        public void FrzTreatment_Inactivate(FrzTreatmentCE dt)
        {
            _DbContext.FrzTreatment_Inactivate(dt);
        }

    }
}
