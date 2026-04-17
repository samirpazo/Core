using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzCtnResponsibleStopDetailCE> FrzCtnResponsibleStopDetail_P(FrzCtnResponsibleStopDetailCE obj)
        {
            return _DbContext.FrzCtnResponsibleStopDetail_P(obj);
        }
    }
}
