using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {

        public List<FrzTypeStateFinalCE> FrzTypeStateFinal_List(FrzTypeStateFinal dt)
        {
            return _DbContext.FrzTypeStateFinal_List(dt);
        }
    }
}
