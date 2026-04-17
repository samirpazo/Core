using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzDamageFrozenCE> FrzDamageFrozen_L(FrzDamageFrozenCE obj);
    }
}
