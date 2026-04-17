using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingWorkStationProcessCE> FrzPackingWorkStationProcess_L(FrzPackingWorkStationProcess fas);
    }
}
