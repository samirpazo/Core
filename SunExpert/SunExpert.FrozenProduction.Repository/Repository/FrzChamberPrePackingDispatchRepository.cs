using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        public FrzChamberPrePackingDispatchCE FrzChamberPrePackingDispatch_Get(FrzChamberPrePackingDispatch obj)
        {
            return _DbContext.FrzChamberPrePackingDispatch_Get(obj);
        }

        public List<FrzChamberPrePackingDispatchCE> FrzChamberPrePackingDispatch_GetGuide(FrzChamberPrePackingDispatchCE obj)
        {
            return _DbContext.FrzChamberPrePackingDispatch_GetGuide(obj);
        }
    }
}
