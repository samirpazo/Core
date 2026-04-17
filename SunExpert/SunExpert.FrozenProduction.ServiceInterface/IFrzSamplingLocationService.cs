using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        //FrzSamplingLocation
        FrzSamplingLocation FrzSamplingLocation_Save(FrzSamplingLocation obj);

        DataTableAdapter FrzSamplingLocation_P(DataTableRequest dr);

        List<FrzSamplingLocationCE> FrzSamplingLocation_L(FrzSamplingLocationCE obj);

    }
}
