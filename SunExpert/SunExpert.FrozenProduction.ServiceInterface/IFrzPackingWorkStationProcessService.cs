using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingWorkStationProcess FrzPackingWorkStationProcess_save(FrzPackingWorkStationProcess obj);

        List<FrzPackingWorkStationProcessCE> FrzPackingWorkStationProcess_L(FrzPackingWorkStationProcess obj);
    }
}
