using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingLinesOutProcess FrzPackingLinesOutProcess_Save(FrzPackingLinesOutProcess obj);

        List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj);

        /*List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj);*/

    }
}
