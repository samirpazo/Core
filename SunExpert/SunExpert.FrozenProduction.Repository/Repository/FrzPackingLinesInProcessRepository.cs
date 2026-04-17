using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesInProcessCE> FrzPackingLinesInProcess_L(FrzPackingLinesInProcess obj)
        {
            return _DbContext.FrzPackingLinesInProcess_L(obj);
        }
    }
}
