using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzBrixFrozenCE> FrzBrixFrozen_L(FrzBrixFrozenCE obj);

        //DataTableAdapter FrzBrixFrozen_P(DataTableRequest dtr);
        //object FrzBrixFrozen_Save(SunExpert.Api.Sunshine.Api.Frozen.FrzBrixFrozen obj);
    }
}
