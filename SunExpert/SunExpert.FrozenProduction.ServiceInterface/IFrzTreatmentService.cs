using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        DataTableAdapter FrzTreatment_P(DataTableRequest dr);

        FrzTreatment FrzTreatment_Save(FrzTreatment obj);

        List<FrzTreatmentCE> FrzTreatment_L(FrzTreatmentCE obj);

        void FrzTreatment_Inactivate(FrzTreatmentCE dt);

    }
}
