using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingLinesInProcess FrzPackingLinesInProcess_Save(FrzPackingLinesInProcess obj);
        List<FrzPackingLinesInProcessCE> FrzPackingLinesInProcess_L(FrzPackingLinesInProcess obj);
    }
}
