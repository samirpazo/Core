using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzBrixFrozenCE> FrzBrixFrozen_L(FrzBrixFrozenCE obj)
        {
            return _DbContext.FrzBrixFrozen_L(obj);
        }
    }
}
