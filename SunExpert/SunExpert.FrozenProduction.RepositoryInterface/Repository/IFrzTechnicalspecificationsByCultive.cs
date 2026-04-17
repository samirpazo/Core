using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzTechnicalspecificationsByCultiveCE> FrzTechnicalspecificationsByCultive_L(FrzTechnicalspecificationsByCultiveCE obj);
    }
}
