using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.RepositoryInterface.Repository
{
    public partial interface IFrozenProductionRepository
    {
        List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutFree_L(FrzPackingLinesOutProcessCE obj);

        /* List<FrzPackingLinesOutProcessCE> FrzPackingLinesOutAll_L(FrzPackingLinesOutProcessCE obj);*/
    }
}
