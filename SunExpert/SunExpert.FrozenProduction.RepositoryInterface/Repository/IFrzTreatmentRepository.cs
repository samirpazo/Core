using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        DataTableAdapter FrzTreatment_P(DataTableRequest dt);
        List<FrzTreatmentCE> FrzTreatment_L(FrzTreatmentCE obj);

        void FrzTreatment_Inactivate(FrzTreatmentCE dt);

    }
}
