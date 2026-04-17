using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        List<FrzTechnicalspecificationsByCultiveCE> FrzTechnicalspecificationsByCultive_L(FrzTechnicalspecificationsByCultiveCE obj);
        FrzTechnicalspecificationsByCultive FrzTechnicalspecificationsByCultive_Save(FrzTechnicalspecificationsByCultive obj);
    }
}
