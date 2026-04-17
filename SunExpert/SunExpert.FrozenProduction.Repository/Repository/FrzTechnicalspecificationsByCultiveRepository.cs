using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzTechnicalspecificationsByCultiveCE> FrzTechnicalspecificationsByCultive_L(FrzTechnicalspecificationsByCultiveCE obj)
        {
            return _DbContext.FrzTechnicalspecificationsByCultive_L(obj);
        }
    }
}
