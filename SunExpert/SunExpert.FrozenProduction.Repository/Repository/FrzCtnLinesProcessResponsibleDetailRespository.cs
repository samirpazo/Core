using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzCtnLinesProcessResponsibleDetailCE> FrzCtnLinesProcessResponsible_L(FrzCtnLinesProcessResponsibleDetailCE obj)
        {
            return _DbContext.FrzCtnLinesProcessResponsible_L(obj);
        }
    }
}
