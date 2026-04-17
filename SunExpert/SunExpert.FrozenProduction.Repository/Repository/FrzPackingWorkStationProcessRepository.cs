using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingWorkStationProcessCE> FrzPackingWorkStationProcess_L(FrzPackingWorkStationProcess obj)
        {
            return _DbContext.FrzPackingWorkStationProcess_L(obj);
        }
    }
}
