using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        FrzPackingLinesGroup FrzPackingLinesGroup_Save(FrzPackingLinesGroupDetailCE obj);
        List<FrzPackingLinesGroupCE> FrzPackingLinesGroup_L(FrzPackingLinesGroupCE obj);

        int FrzPackingLinesGroupStatus_U(FrzPackingLinesGroupCE obj);
    }


}
