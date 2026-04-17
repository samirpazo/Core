using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzMaturityFrozenCE> FrzMaturityFrozen_L(FrzMaturityFrozenCE obj)
        {
            return _DbContext.FrzMaturityFrozen_L(obj);
        }
    }
}
