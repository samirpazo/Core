using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public List<FrzPackingLinesProcessResponsibleCE> FrzPackingLinesProcessResponsible_L(FrzPackingLinesProcessResponsible obj)
        {
            return _DbContext.FrzPackingLinesProcessResponsible_L(obj);
        }
    }
}
