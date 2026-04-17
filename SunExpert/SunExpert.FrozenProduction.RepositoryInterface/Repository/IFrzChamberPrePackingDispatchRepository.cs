using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        FrzChamberPrePackingDispatchCE FrzChamberPrePackingDispatch_Get(FrzChamberPrePackingDispatch obj);
        List<FrzChamberPrePackingDispatchCE> FrzChamberPrePackingDispatch_GetGuide(FrzChamberPrePackingDispatchCE obj);
    }
}
