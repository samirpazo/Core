using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzTypeStateFinal FrzTypeStateFinal_Save(FrzTypeStateFinal obj);
        List<FrzTypeStateFinalCE> FrzTypeStateFinal_List(FrzTypeStateFinal obj);
    }
}
