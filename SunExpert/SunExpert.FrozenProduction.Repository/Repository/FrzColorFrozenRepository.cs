using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzColorFrozenCE> FrzColorFrozen_L(FrzColorFrozenCE obj)
        {
            return _DbContext.FrzColorFrozen_L(obj);
        }
    }
}
