using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzChamberPrePackingDispatch FrzChamberPrePackingDispatch_Save(FrzChamberPrePackingDispatch obj);
        FrzChamberPrePackingDispatchCE FrzChamberPrePackingDispatch_Get(FrzChamberPrePackingDispatch obj);
        List<FrzChamberPrePackingDispatchCE> FrzChamberPrePackingDispatch_GetGuide(FrzChamberPrePackingDispatchCE obj);
    }
}
