using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzDamageFrozenCE> FrzDamageFrozen_L(FrzDamageFrozenCE obj)
        {
            return _DbContext.FrzDamageFrozen_L(obj);
        }
    }
}
